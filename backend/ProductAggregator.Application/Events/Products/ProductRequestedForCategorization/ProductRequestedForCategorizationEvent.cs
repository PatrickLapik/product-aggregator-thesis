using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.Events.Products.ProductRequestedForCategorization;

public record ProductRequestedForCategorizationEvent(ProductId ProductId) : IApplicationEvent;
