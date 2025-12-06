using MediatR;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.Features.Vendors.Commands.Create;

public class CreateVendorHandler(IVendorRepository _repo) : IRequestHandler<CreateVendorCommand, VendorId>
{
    public async Task<VendorId> Handle(CreateVendorCommand command, CancellationToken cancellationToken)
    {
        var vendor = new Vendor(
            VendorId.From(Guid.NewGuid()),
            VendorName.From(command.Name),
            Url.From(command.WebsiteUrl)
        );

        var vendorId = await _repo.CreateAsync(vendor, cancellationToken);
        
        return vendorId;
    }
}