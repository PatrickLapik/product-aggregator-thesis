using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Domain.Abstractions.Repositories;

public interface IVendorRepository
{
    Task<VendorId> CreateAsync(Vendor vendor, CancellationToken token = default);
    Task<Vendor?> GetById(VendorId vendorId, CancellationToken token = default);
}
