using System.Data;
using Dapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProductAggregator.Application.Options;
using Quartz;

namespace ProductAggregator.Infrastructure.BackgroundJobs;

public class CleanOutboxMessagesJob(
    IDbConnection db,
    IOptions<OutboxOptions> options,
    ILogger<CleanOutboxMessagesJob> logger
) : IJob
{
    private readonly IDbConnection _db = db;
    private readonly ILogger<CleanOutboxMessagesJob> _logger = logger;

    private readonly string _successfulCleanInterval = options
        .Value
        .SuccessfulMessagesCleanInterval;
    private readonly string _failedCleanInterval = options.Value.FailedMessagesCleanInterval;
    private readonly int _maxRetryCount = options.Value.MaxRetryCount;

    public async Task Execute(IJobExecutionContext context)
    {
        var sql = $"""
            DELETE FROM "OutboxMessages"
            WHERE "SuccessfullyProcessedOn" < NOW() - (@SuccessfulCleanInterval::INTERVAL);

            DELETE FROM "OutboxMessages"
            WHERE "RetryCount" >= @MaxRetryCount
                AND "NextRetryAttemptOn" < NOW() - (@FailedCleanInterval::INTERVAL);
            """;

        _logger.LogInformation("Cleaning outbox messages");

        await _db.ExecuteAsync(
            sql,
            new
            {
                SuccessfulCleanInterval = _successfulCleanInterval,
                MaxRetryCount = _maxRetryCount,
                FailedCleanInterval = _failedCleanInterval,
            }
        );
    }
}
