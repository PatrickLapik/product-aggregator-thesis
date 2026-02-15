using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Application.Events.Products.ProductRequestedForCategorization;

public record ProductRequestedForCategorizationEvent(Guid ProductId) : IApplicationEvent;
