using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;

public record VendorProductMatchResponse(
    Guid? ProductId,
    string Reasoning
);