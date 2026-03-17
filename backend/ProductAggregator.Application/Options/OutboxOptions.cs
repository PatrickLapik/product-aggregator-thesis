namespace ProductAggregator.Application.Options;

public class OutboxOptions
{
    public int MessagesBatchCount { get; init; } = 10;
    public int MaxRetryCount { get; init; } = 5;
    public int MaxRetryDelaySeconds { get; init; } = 3600;
    public double MinPollDelaySeconds { get; init; } = 0.5;
    public double MaxPollDelaySeconds { get; init; } = 60;
    public int JobConcurrentInstances { get; init; } = 2;
    public string SuccessfulMessagesCleanInterval { get; init; } = "3 days";
    public string FailedMessagesCleanInterval { get; init; } = "7 days";
}
