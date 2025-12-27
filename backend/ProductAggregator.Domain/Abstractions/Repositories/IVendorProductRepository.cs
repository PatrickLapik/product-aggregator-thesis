using ProductAggregator.Domain.Entities.VendorProductAggregate;

namespace ProductAggregator.Domain.Abstractions.Repositories;

public interface IVendorProductRepository
{
    Task<VendorProduct?> GetBySkuAsync(string sku, CancellationToken cancellationToken);
}