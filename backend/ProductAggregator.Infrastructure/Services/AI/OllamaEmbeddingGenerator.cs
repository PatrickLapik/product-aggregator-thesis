using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Infrastructure.Options;

namespace ProductAggregator.Infrastructure.Services.AI;

public class OllamaEmbeddingGenerator(HttpClient client, IOptions<OllamaOptions> options, ILogger<OllamaEmbeddingGenerator> logger) : IEmbeddingGenerator
{
    public async Task<float[]> GenerateEmbeddingAsync(string input, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Client base url {baseUrl}", client.BaseAddress);

        using HttpResponseMessage response = await client.PostAsJsonAsync("embed", new { model = options.Value.Embedding.Model, input }, cancellationToken);
        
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