namespace ProductAggregator.Application.Abstractions.Services;

public interface IImageComparisonService
{
    Task<float> ByPHash(string imageUrl1, string imageUrl2);
}
