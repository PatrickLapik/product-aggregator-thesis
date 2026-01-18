using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.Events.VendorProducts.VendorProductMatchNotFoundViaSku;

public record VendorProductMatchNotFoundViaSkuEvent(
    VendorId VendorId,
    VendorProductModel Model
): IApplicationEvent;