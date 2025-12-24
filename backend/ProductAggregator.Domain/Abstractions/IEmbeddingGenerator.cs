namespace ProductAggregator.Domain.Abstractions;

public interface IEmbeddingGenerator
{
    Task<float[]> GenerateEmbeddingAsync(string input, CancellationToken cancellationToken = default);
}