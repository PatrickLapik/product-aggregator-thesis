using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.AI.ProductCategorization;

public record ProductCategorizationContextRequest(
    ProductId ProductId
);