using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Infrastructure.Mappers;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class PriceRepository(AppDbContext context, PriceMapper mapper) : IPriceRepository
{
    public async Task<PriceId> CreateAsync(Price price, CancellationToken cancellationToken = default)
    {
        var ef = mapper.ToEF(price);

        await context.AddAsync(ef, cancellationToken);

        return price.Id;
    }

    public async Task<PriceId> UpdateAsync(Price price, CancellationToken cancellationToken = default)
    {
        var ef = mapper.ToEF(price);

        context.Update(ef);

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

        return mapper.ToAggregate(currentPrice);
    }
}