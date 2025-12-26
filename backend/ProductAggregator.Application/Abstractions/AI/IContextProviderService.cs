using ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;

namespace ProductAggregator.Application.Abstractions.AI;

public interface IContextProviderService
{
    Task<List<VendorProductContext>> GetSimilarVendorProductsAsync(CreateVendorProductModelWithEmbedding vendorProduct, CancellationToken cancellationToken);
}