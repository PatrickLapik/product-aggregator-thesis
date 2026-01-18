using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.ProductAggregate;
using MediaAggregate = ProductAggregator.Domain.Entities.MediaAggregate.Media;

namespace ProductAggregator.Application.Events.Media.ProductMediaRequestedForUpload;

public record ProductMediaRequestedForUploadEvent(
    MediaAggregate Aggregate,
    ProductId ProductId,
    string Url
) : IApplicationEvent;
