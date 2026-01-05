using ProductAggregator.Application.AI.VendorProductMatching;

namespace ProductAggregator.Application.Abstractions.AI;

public interface IContextProviderService
{
    Task<List<VendorProductContext>> GetSimilarVendorProductsAsync(VendorProductModelWithEmbedding vendorProduct, CancellationToken cancellationToken = default);
}