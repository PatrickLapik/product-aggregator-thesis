
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.VendorAggregate;

namespace ProductAggregator.Application.Vendors.Commands;

public class CreateVendorCommandHandler(IVendorRepository _repo)
{
    public async Task<VendorId> Handle(CreateVendorCommand command)
    {
        var vendor = new Vendor(
            VendorId.From(Guid.NewGuid()),
            VendorName.From(command.Name),
            Url.From(command.WebsiteUrl)
        );

        var vendorId = await _repo.CreateAsync(vendor);
        
        return vendorId;
    } 
}