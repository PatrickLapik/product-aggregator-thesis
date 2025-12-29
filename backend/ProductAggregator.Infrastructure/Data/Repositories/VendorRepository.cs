using ProductAggregator.Infrastructure.Mappers;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class VendorRepository(AppDbContext context, VendorMapper mapper, IUnitOfWork uow) 
    : BaseRepository<Vendor>(uow), IVendorRepository
{
    public async Task<VendorId> CreateAsync(Vendor vendor, CancellationToken cancellationToken)
    {
        var vendorEf = mapper.ToEF(vendor);

        await context.AddAsync(vendorEf, cancellationToken);

        return Track(vendor).Id;
    }
}