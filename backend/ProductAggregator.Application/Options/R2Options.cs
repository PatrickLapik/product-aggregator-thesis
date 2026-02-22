namespace ProductAggregator.Application.Options;

public sealed class R2Options
{
    public required string AccountId { get; init; }
    public required string AccessKeyId { get; init; }
    public required string SecretAccessKey { get; init; }
    public required string ObjectAccessBaseUrl { get; init; }
}
