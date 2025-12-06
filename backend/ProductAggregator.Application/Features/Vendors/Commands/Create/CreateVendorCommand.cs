using MediatR;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.Vendors.Commands.Create;

public sealed record CreateVendorCommand(
    string Name,
    string WebsiteUrl
) : IRequest<VendorId>;
