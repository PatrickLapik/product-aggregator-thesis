namespace ProductAggregator.Application.Abstractions.AI;

public interface IEmbeddingService
{
    Task<float[]> GenerateEmbeddingAsync(string input, CancellationToken cancellationToken = default);
}