using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Application.Events.VendorProducts.VendorProductCreated;

public record VendorProductCreatedEvent(Guid VendorId, VendorProductModel VendorProduct)
    : IApplicationEvent;
