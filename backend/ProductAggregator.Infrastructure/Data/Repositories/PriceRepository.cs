using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class PriceRepository(AppDbContext context) : IPriceRepository
{
    public async Task<PriceId> CreateAsync(Price price, CancellationToken cancellationToken = default)
    {
        await context.AddAsync(price, cancellationToken);

        return price.Id;
    }

    public async Task<PriceId> UpdateAsync(Price price, CancellationToken cancellationToken = default)
    {
        context.Update(price);

        return price.Id;
    }

    public async Task<Price> GetCurrentPriceAsync(VendorId vendorId, ProductId productId, CancellationToken cancellationToken = default)
    {
        var currentPrice = await context
            .Prices
            .AsNoTracking()
            .Where(
                p => p.VendorId == vendorId.Value &&
                p.ProductId == productId.Value &&
                p.ValidTo == null
            )
            .SingleAsync(cancellationToken);

        return currentPrice;
    }
}