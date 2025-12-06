namespace ProductAggregator.Domain.VendorAggregate;

public interface IVendorRepository
{
    Task<VendorId> CreateAsync(Vendor vendor);
}