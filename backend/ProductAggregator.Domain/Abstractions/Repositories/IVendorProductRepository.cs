using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;

namespace ProductAggregator.Domain.Abstractions.Repositories;

public interface IVendorProductRepository
{
    Task<VendorProduct?> GetBySkuAsync(Text sku, CancellationToken cancellationToken);
    Task<(VendorId, ProductId)> CreateAsync(
        VendorProduct vendorProduct,
        CancellationToken cancellationToken
    );
    Task<VendorProduct?> GetByVendorIdAndProductId(
        VendorId vendorId,
        ProductId productId,
        CancellationToken cancellationToken
    );

    Task<List<VendorProduct>> GetByProductIdAsync(
        ProductId productId,
        CancellationToken cancellationToken
    );
}
