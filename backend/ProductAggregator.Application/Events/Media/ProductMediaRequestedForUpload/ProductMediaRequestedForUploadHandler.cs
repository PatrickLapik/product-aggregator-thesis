using MediatR;
using ProductAggregator.Application.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.MediaAggregate;

namespace ProductAggregator.Application.Events.Media.ProductMediaRequestedForUpload;

public class ProductMediaRequestedForUploadHandler(
    IProductMediaRepository productMediaRepository,
    IMediaSourceClient mediaSourceClient,
    IObjectStorage r2
) : INotificationHandler<ProductMediaRequestedForUploadEvent>
{
    private readonly IObjectStorage _r2 = r2;

    public async Task Handle(
        ProductMediaRequestedForUploadEvent notification,
        CancellationToken cancellationToken
    )
    {
        var media =
            await productMediaRepository.GetByIdAsync(notification.Aggregate.Id, cancellationToken)
            ?? throw new InvalidOperationException(
                $"Media {notification.Aggregate.Id} not found, not uploading to R2"
            );

        var response = await mediaSourceClient.DownloadAsync(notification.Url, cancellationToken);

        media.SetSize(MediaSize.From(response.Size ?? 0));

        await _r2.UploadAsync("product-aggregator", media.Key.Value, response.Stream);
    }
}
