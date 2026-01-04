using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.ProductAggregate;
using MediaAggregate = ProductAggregator.Domain.Entities.MediaAggregate.Media;

namespace ProductAggregator.Application.IntegrationEvents.Media;

public record ProductMediaRequestedForUploadIntegrationEvent(
    MediaAggregate Aggregate,
    ProductId ProductId,
    string Url
) : IIntegrationEvent;