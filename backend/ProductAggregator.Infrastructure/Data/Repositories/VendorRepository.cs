using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class VendorRepository(AppDbContext context) 
    : IVendorRepository
{
    public async Task<VendorId> CreateAsync(Vendor vendor, CancellationToken cancellationToken)
    {
        await context.AddAsync(vendor, cancellationToken);

        return vendor.Id;
    }
}