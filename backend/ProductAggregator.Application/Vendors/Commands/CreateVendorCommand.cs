using MediatR;
using ProductAggregator.Domain.VendorAggregate;

namespace ProductAggregator.Application.Vendors.Commands;

public sealed record CreateVendorCommand(
    string Name,
    string WebsiteUrl
) : IRequest<VendorId>;
