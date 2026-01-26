using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Application.Events.VendorProducts.VendorProductRecieved;

public record VendorProductRecievedEvent(Guid VendorId, VendorProductModel VendorProduct)
    : IApplicationEvent;
