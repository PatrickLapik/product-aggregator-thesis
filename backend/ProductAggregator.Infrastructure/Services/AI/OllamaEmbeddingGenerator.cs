using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Infrastructure.Options;

namespace ProductAggregator.Infrastructure.Services.AI;

public class OllamaEmbeddingGenerator(HttpClient client, IOptions<OllamaEmbeddingOptions> options) : IEmbeddingGenerator
{
    public async Task<float[]> GenerateEmbeddingAsync(string input, CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response = await client.PostAsJsonAsync("", new { model = options.Value.Model, input }, cancellationToken);
        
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