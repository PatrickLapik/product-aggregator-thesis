using MediatR;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.Features.Vendors.Commands.Create;

public sealed record CreateVendorCommand(string Name, string WebsiteUrl, string LogoUrl)
    : IRequest<VendorId>;

public class CreateVendorHandler(IVendorRepository repo, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateVendorCommand, VendorId>
{
    public async Task<VendorId> Handle(
        CreateVendorCommand command,
        CancellationToken cancellationToken
    )
    {
        var vendor = new Vendor(
            VendorId.From(Guid.NewGuid()),
            VendorName.From(command.Name),
            Url.From(command.WebsiteUrl),
            command.LogoUrl
        );

        var vendorId = await repo.CreateAsync(vendor, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return vendorId;
    }
}
