using ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;

namespace ProductAggregator.Application.Abstractions.AI;

public interface IContextProviderService
{
    Task<List<VendorProductContext>> GetSimilarVendorProductsAsync(VendorProductModelWithEmbedding vendorProduct, CancellationToken cancellationToken = default);
}