using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Infrastructure.Options;

namespace ProductAggregator.Infrastructure.Services.AI;

public class OllamaEmbeddingService(HttpClient client, IOptions<OllamaOptions> options) : IEmbeddingService
{
    public async Task<float[]> GenerateEmbeddingAsync(string input, CancellationToken cancellationToken = default)
    {
        var request = new
        {
            model = options.Value.Embedding.Model,
            input
        };

        using HttpResponseMessage response = await client.PostAsJsonAsync("embed", request, cancellationToken);
        
        response.EnsureSuccessStatusCode();

        var embeddingResponse = await response.Content.ReadFromJsonAsync<OllamaEmbeddingResponse>(cancellationToken);
        
        if (embeddingResponse == null || embeddingResponse.Embeddings.Length == 0)
        {
            throw new InvalidOperationException("Failed to generate embedding.");
        }
        
        return embeddingResponse.Embeddings[0];
    }
    
    private class OllamaEmbeddingResponse
    {
        public float[][] Embeddings { get; set; } = [];
    }
}