using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.IntegrationEvents.VendorProduct;

public record VendorProductMatchNotFoundViaEanIntegrationEvent(
    VendorId VendorId,
    CreateVendorProductModel Model
): IIntegrationEvent;