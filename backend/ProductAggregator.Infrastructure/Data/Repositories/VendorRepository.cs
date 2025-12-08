using ProductAggregator.Infrastructure.Mappers;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class VendorRepository(AppDbContext context, VendorMapper mapper) : IVendorRepository
{
    public async Task<VendorId> CreateAsync(Vendor vendor, CancellationToken cancellationToken)
    {
        var vendorEf = mapper.ToEF(vendor);

        await context.AddAsync(vendorEf, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return vendor.Id;
    }
}