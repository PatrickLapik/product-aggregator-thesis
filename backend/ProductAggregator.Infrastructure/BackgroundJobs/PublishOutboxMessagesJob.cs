using System.Reflection;
using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProductAggregator.Domain.Abstractions;
using Quartz;

namespace ProductAggregator.Infrastructure.BackgroundJobs;

public class PublishOutboxMessagesJob(
    AppDbContext dbContext,
    IUnitOfWork uow,
    IPublisher publisher,
    ILogger<PublishOutboxMessagesJob> logger
) : IJob
{
    private readonly AppDbContext _db = dbContext;
    private readonly IPublisher _publisher = publisher;
    private readonly ILogger<PublishOutboxMessagesJob> _logger = logger;
    private readonly int MessagesBatchCount = 10;
    private readonly int MaxRetryCount = 5;
    private readonly int MaxRetryDelaySeconds = 3600;
    private static readonly Assembly ApplicationAssembly = typeof(Application.DependencyInjection).Assembly;

    public async Task Execute(IJobExecutionContext context)
    {
        var messages = await _db.OutboxMessages
            .Where(m => m.SuccessfullyProcessedOn == null
                && m.RetryCount <= MaxRetryCount
                && (m.NextRetryAttemptOn == null || m.NextRetryAttemptOn <= DateTime.UtcNow))
            .OrderBy(m => m.OccuredOn)
            .Take(MessagesBatchCount)
            .ToListAsync();

        foreach (var m in messages)
        {
            try
            {
                var messageType = ApplicationAssembly.GetType(m.Type) ?? throw new InvalidOperationException($"Message Type {m.Type} possibly Not From this Project");
                var deserializedMessage = JsonSerializer.Deserialize(m.Content, messageType) ?? throw new InvalidOperationException("Failed to deserialize message content");

                await _publisher.Publish(deserializedMessage);

                m.SuccessfullyProcessedOn = DateTime.UtcNow;
                m.Error = null;
            }
            catch (Exception ex)
            {
                m.RetryCount++;
                m.Error = ex.Message;

                if (m.RetryCount >= MaxRetryCount)
                {
                    m.NextRetryAttemptOn = null;
                    _logger.LogCritical(ex,
                        "Outbox Message {MessageId} ({MessageType}) failed after {RetryCount} attempts. Moving to Dead Letter.",
                        m.Id, m.Type, m.RetryCount
                    );
                    continue;
                }

                var delaySeconds = Math.Min(MaxRetryDelaySeconds, Math.Pow(4, m.RetryCount) * 10);
                m.NextRetryAttemptOn = DateTime.UtcNow.AddSeconds(delaySeconds);
                
                _logger.LogWarning("Retry {Count} for Outbox Message {MessageId}. Next retry attempt on {AttemptOn}", m.RetryCount, m.Id, m.NextRetryAttemptOn);
            }
        }

        await uow.SaveChangesAsync();
    }
}