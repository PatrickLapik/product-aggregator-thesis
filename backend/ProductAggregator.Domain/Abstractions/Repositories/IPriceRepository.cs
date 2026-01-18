using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Domain.Abstractions.Repositories;

public interface IPriceRepository
{
    Task<PriceId> CreateAsync(Price price, CancellationToken cancellationToken = default);
    Task<PriceId> UpdateAsync(Price price, CancellationToken cancellationToken = default);
    Task<Price> GetCurrentPriceAsync(
        VendorId vendorId,
        ProductId productId,
        CancellationToken cancellationToken = default
    );
}
