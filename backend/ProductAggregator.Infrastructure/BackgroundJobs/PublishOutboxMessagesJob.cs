using System.Reflection;
using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Infrastructure.Data;
using ProductAggregator.Infrastructure.Data.Entities;
using Quartz;
using Vogen;

namespace ProductAggregator.Infrastructure.BackgroundJobs;

[DisallowConcurrentExecution]
public class PublishOutboxMessagesJob(
    AppDbContext dbContext,
    IUnitOfWork uow,
    ILogger<PublishOutboxMessagesJob> logger,
    IServiceScopeFactory serviceScopeFactory
) : IJob
{
    private readonly AppDbContext _db = dbContext;
    private readonly ILogger<PublishOutboxMessagesJob> _logger = logger;
    private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;
    private readonly int MessagesBatchCount = 10;
    private readonly int MaxRetryCount = 5;
    private readonly int MaxRetryDelaySeconds = 3600;
    private readonly double MinPollDelaySeconds = 0.5;
    private readonly double MaxPollDelaySeconds = 60;
    private readonly string CurrentPollDelayKey = "CurrentPollDelay";
    private static readonly Assembly ApplicationAssembly =
        typeof(Application.DependencyInjection).Assembly;

    public async Task Execute(IJobExecutionContext context)
    {
        var messages = await _db
            .OutboxMessages.Where(m =>
                m.SuccessfullyProcessedOn == null
                && m.RetryCount <= MaxRetryCount
                && (m.NextRetryAttemptOn == null || m.NextRetryAttemptOn <= DateTime.UtcNow)
            )
            .OrderBy(m => m.OccuredOn)
            .Take(MessagesBatchCount)
            .ToListAsync();

        await ProcessMessagesAsync(messages);

        await uow.SaveChangesAsync();

        var currentPollDelay = context.MergedJobDataMap.GetDouble(CurrentPollDelayKey);

        var nextPollDelay =
            messages.Count > 0
                ? MinPollDelaySeconds
                : Math.Min(MaxPollDelaySeconds, currentPollDelay * 2);

        var newTrigger = TriggerBuilder
            .Create()
            .WithIdentity(context.Trigger.Key)
            .StartAt(DateTimeOffset.Now.AddSeconds(nextPollDelay))
            .UsingJobData(CurrentPollDelayKey, nextPollDelay)
            .Build();

        await context.Scheduler.RescheduleJob(context.Trigger.Key, newTrigger);
    }

    private async Task ProcessMessagesAsync(List<OutboxMessagesEF> messages)
    {
        foreach (var m in messages)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var scopedDb = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var scopedPublisher = scope.ServiceProvider.GetRequiredService<IPublisher>();
            var scopedUow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            try
            {
                var messageType =
                    ApplicationAssembly.GetType(m.Type)
                    ?? throw new InvalidOperationException(
                        $"Message Type {m.Type} possibly Not From this Project"
                    );
                var deserializedMessage =
                    JsonSerializer.Deserialize(m.Content, messageType)
                    ?? throw new InvalidOperationException("Failed to deserialize message content");

                await scopedPublisher.Publish(deserializedMessage);

                m.SuccessfullyProcessedOn = DateTime.UtcNow;
                m.Error = null;

                await scopedUow.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                m.RetryCount++;
                m.Error = ex.Message;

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

                if (m.RetryCount >= MaxRetryCount)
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

                var delaySeconds = Math.Min(MaxRetryDelaySeconds, Math.Pow(4, m.RetryCount) * 10);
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
}
