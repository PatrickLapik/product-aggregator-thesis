using Pgvector;
using ProductAggregator.Application.Events.VendorProducts;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.Abstractions.Services;

public interface IVendorProductCreationService
{
    Task CreateVendorProductAsync(
        VendorId vendorId,
        ProductId? productId,
        VendorProductModel model,
        CancellationToken cancellationToken = default
    );

    Task CreateVendorProductAsync(
        VendorId vendorId,
        ProductId? productId,
        VendorProductModel model,
        Vector embedding,
        CancellationToken cancellationToken = default
    );
}
