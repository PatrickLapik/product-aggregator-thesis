using ProductAggregator.Application.Abstractions;

namespace ProductAggregator.Infrastructure.Services.Clients;

public class MediaSourceClient(HttpClient httpClient) : IMediaSourceClient
{
    public async Task<MediaDownload> DownloadAsync(string url, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetAsync(
            url,
            cancellationToken
        );
        
        response.EnsureSuccessStatusCode();

        var size = response.Content.Headers.ContentLength;
        
        var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

        return new MediaDownload(stream, size);
    }
}