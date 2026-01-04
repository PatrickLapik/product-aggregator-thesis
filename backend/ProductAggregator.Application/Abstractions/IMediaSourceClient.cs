namespace ProductAggregator.Application.Abstractions;

public sealed record MediaDownload(
    Stream Stream,
    long? Size
);

public interface IMediaSourceClient
{
    Task<MediaDownload> DownloadAsync(string url, CancellationToken cancellationToken = default);
}