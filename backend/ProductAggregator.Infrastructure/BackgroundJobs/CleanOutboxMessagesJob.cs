using System.Data;
using Dapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProductAggregator.Infrastructure.Options;
using Quartz;

namespace ProductAggregator.Infrastructure.BackgroundJobs;

public class CleanOutboxMessagesJob(
    IDbConnection db,
    IOptions<GeneralOptions> options,
    ILogger<CleanOutboxMessagesJob> logger
) : IJob
{
    private readonly IDbConnection _db = db;
    private readonly ILogger<CleanOutboxMessagesJob> _logger = logger;

    private readonly string cleanInterval = options.Value.OutboxMessagesCleanInterval;

    public async Task Execute(IJobExecutionContext context)
    {
        var sql = $"""
                DELETE FROM "OutboxMessages"
                WHERE "SuccessfullyProcessedOn" < NOW() - INTERVAL '{cleanInterval}';
            """;

        _logger.LogInformation(
            "Cleaning successfully processed outbox messages older than {Interval}",
            cleanInterval
        );

        await _db.ExecuteAsync(sql);
    }
}
