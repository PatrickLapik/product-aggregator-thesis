namespace ProductAggregator.Application.Abstractions.Services;

public interface IImageComparisonService
{
    Task<float?> ByPhashAndColorSim(string imageUrl1, string imageUrl2);
}
