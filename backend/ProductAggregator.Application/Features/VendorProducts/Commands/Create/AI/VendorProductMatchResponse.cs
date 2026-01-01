using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;

public record VendorProductMatchResponse(
    ProductId? ProductId,
    string Reasoning
);