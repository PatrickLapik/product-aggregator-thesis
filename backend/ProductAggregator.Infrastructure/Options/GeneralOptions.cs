namespace ProductAggregator.Infrastructure.Options;

public class GeneralOptions
{
    public string OutboxMessagesCleanInterval { get; set; } = "3 days";
}
