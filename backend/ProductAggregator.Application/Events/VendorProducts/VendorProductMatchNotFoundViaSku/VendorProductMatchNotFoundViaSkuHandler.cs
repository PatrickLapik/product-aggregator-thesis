using MediatR;
using ProductAggregator.Application.Abstractions.Services;
using ProductAggregator.Application.Events.VendorProducts.VendorProductMatchNotFoundViaEan;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.Events.VendorProducts.VendorProductMatchNotFoundViaSku;

public record QueryRow(string VendorName, int ProductCount);

public class VendorProductMatchNotFoundViaSkuHandler(
    IUnitOfWork uow,
    IProductRepository productRepository,
    IVendorProductCreationService vendorProductCreationService
) : INotificationHandler<VendorProductMatchNotFoundViaSkuEvent>
{
    public async Task Handle(
        VendorProductMatchNotFoundViaSkuEvent notification,
        CancellationToken cancellationToken
    )
    {
        var ean = notification.Model.Product?.Ean;

        var existingProduct =
            ean == null ? null : await productRepository.GetByEanAsync(ean, cancellationToken);

        var shouldGoForMatching = true;

        if (ean is not null)
            shouldGoForMatching = await productRepository.ShouldGoForMatching(cancellationToken);

        if (existingProduct is null && shouldGoForMatching)
        {
            uow.AddApplicationEvent(
                new VendorProductMatchNotFoundViaEanEvent(notification.VendorId, notification.Model)
            );

            return;
        }

        await vendorProductCreationService.CreateVendorProductAsync(
            notification.VendorId,
            existingProduct?.Id,
            notification.Model,
            cancellationToken
        );
    }
}
