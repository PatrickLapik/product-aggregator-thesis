namespace ProductAggregator.Infrastructure.Options;

public sealed class RabbitMQOptions
{
    public string User { get; init; } = null!;
    public string Password { get; init; } = null!;
    public string Host { get; init; } = null!;
    public int Port { get; init; }
    public string Queue { get; init; } = null!;
    public string Exchange { get; init; } = null!;
    public string PriceRoutingKey { get; init; } = null!;
    public string ProductRoutingKey { get; init; } = null!;
}
