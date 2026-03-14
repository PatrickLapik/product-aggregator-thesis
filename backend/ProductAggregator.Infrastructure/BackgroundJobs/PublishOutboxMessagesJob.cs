using System.Reflection;
using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Application.Options;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Infrastructure.Data;
using ProductAggregator.Infrastructure.Data.Entities;
using Quartz;
using Vogen;

namespace ProductAggregator.Infrastructure.BackgroundJobs;

public class PublishOutboxMessagesJob(
    AppDbContext dbContext,
    IUnitOfWork uow,
    IOptions<OutboxOptions> options,
    ILogger<PublishOutboxMessagesJob> logger,
    IPublisher publisher
) : IJob
{
    private readonly OutboxOptions _outboxOptions = options.Value;
    private readonly AppDbContext _db = dbContext;
    private readonly IUnitOfWork _uow = uow;
    private readonly ILogger<PublishOutboxMessagesJob> _logger = logger;
    private readonly IPublisher _publisher = publisher;
    private readonly string CurrentPollDelayKey = "CurrentPollDelay";
    private static readonly Assembly ApplicationAssembly =
        typeof(Application.DependencyInjection).Assembly;

    public async Task Execute(IJobExecutionContext context)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        var messages = await _db
            .OutboxMessages.FromSqlRaw(
                $"""
                SELECT *
                FROM "OutboxMessages" om
                WHERE om."SuccessfullyProcessedOn" IS NULL
                    AND om."RetryCount" < @MaxRetryCount
                    AND (om."NextRetryAttemptOn" IS NULL OR om."NextRetryAttemptOn" <= NOW())
                ORDER BY om."OccuredOn"
                FOR UPDATE SKIP LOCKED
                LIMIT @MessageBatchCount
                """,
                new NpgsqlParameter("MaxRetryCount", _outboxOptions.MaxRetryCount),
                new NpgsqlParameter("MessageBatchCount", _outboxOptions.MessagesBatchCount)
            )
            .ToListAsync();

        await ProcessMessagesAsync(messages, transaction);

        await _uow.SaveChangesAsync();
        await transaction.CommitAsync();

        var currentPollDelay = context.MergedJobDataMap.GetDouble(CurrentPollDelayKey);

        var nextPollDelay =
            messages.Count > 0
                ? _outboxOptions.MinPollDelaySeconds
                : Math.Min(_outboxOptions.MaxPollDelaySeconds, currentPollDelay * 2);

        RescheduleNewJob(context: context, nextPollDelay: nextPollDelay);
    }

    private async Task ProcessMessagesAsync(
        List<OutboxMessagesEF> messages,
        IDbContextTransaction transaction
    )
    {
        foreach (var m in messages)
        {
            var savePointName = $"BeforeProcessingMessage-{m.Id}";

            try
            {
                await transaction.CreateSavepointAsync(savePointName);
                _uow.CreateEventsSavepoint(savePointName);

                var messageType =
                    ApplicationAssembly.GetType(m.Type)
                    ?? throw new InvalidOperationException(
                        $"Message Type {m.Type} possibly Not From this Project"
                    );
                var deserializedMessage =
                    JsonSerializer.Deserialize(m.Content, messageType)
                    ?? throw new InvalidOperationException("Failed to deserialize message content");

                await _publisher.Publish(deserializedMessage);

                m.SuccessfullyProcessedOn = DateTime.UtcNow;
                m.Error = null;
                m.NextRetryAttemptOn = null;
            }
            catch (Exception ex)
            {
                await transaction.RollbackToSavepointAsync(savePointName);
                _uow.RollbackToEventsSavepoint(savePointName);

                m.Error = ex.Message;

                if (m.RetryCount >= _outboxOptions.MaxRetryCount)
                {
                    m.NextRetryAttemptOn = null;
                    _logger.LogCritical(
                        ex,
                        "Outbox Message {MessageId} ({MessageType}) failed after {RetryCount} attempts. Moving to Dead Letter.",
                        m.Id,
                        m.Type,
                        m.RetryCount
                    );
                    continue;
                }

                m.RetryCount++;

                switch (ex)
                {
                    case ValueObjectValidationException:
                        // Don't want to run messages again which will fail anyway
                        m.NextRetryAttemptOn = null;
                        _logger.LogWarning(
                            "Value object validation exception occured, aborting all together"
                        );
                        continue;
                    case BusinessRuleException:
                        m.NextRetryAttemptOn = null;
                        _logger.LogWarning(
                            "Business rule exception occured, aborting all together"
                        );
                        continue;
                    default:
                        break;
                }

                var delaySeconds = Math.Min(
                    _outboxOptions.MaxRetryDelaySeconds,
                    Math.Pow(4, m.RetryCount) * 10
                );
                m.NextRetryAttemptOn = DateTime.UtcNow.AddSeconds(delaySeconds);

                _logger.LogWarning(
                    "Retry {Count} for Outbox Message {MessageId}. Next retry attempt on {AttemptOn}",
                    m.RetryCount,
                    m.Id,
                    m.NextRetryAttemptOn
                );
            }
        }
    }

    private void RescheduleNewJob(IJobExecutionContext context, double nextPollDelay)
    {
        var newTrigger = TriggerBuilder
            .Create()
            .WithIdentity(context.Trigger.Key)
            .StartAt(DateTimeOffset.Now.AddSeconds(nextPollDelay))
            .UsingJobData(CurrentPollDelayKey, nextPollDelay)
            .Build();

        context.Scheduler.RescheduleJob(context.Trigger.Key, newTrigger).GetAwaiter().GetResult();
    }
}

public record EmptyAppEvent : IApplicationEvent;
