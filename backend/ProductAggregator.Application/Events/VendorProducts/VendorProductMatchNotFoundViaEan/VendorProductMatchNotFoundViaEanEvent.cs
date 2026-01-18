using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.Events.VendorProducts.VendorProductMatchNotFoundViaEan;

public record VendorProductMatchNotFoundViaEanEvent(
    VendorId VendorId,
    VendorProductModel Model
): IApplicationEvent;