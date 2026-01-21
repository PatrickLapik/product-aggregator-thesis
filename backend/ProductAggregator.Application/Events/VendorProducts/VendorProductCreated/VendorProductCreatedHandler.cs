using MediatR;
using ProductAggregator.Application.Events.VendorProducts.VendorProductMatchNotFoundViaSku;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.Events.VendorProducts.VendorProductCreated;

public class VendorProductCreateHandler(
    IUnitOfWork uow,
    IVendorProductRepository vendorProductRepository,
    IVendorRepository vendorRepository,
    IPriceRepository priceRepository
) : INotificationHandler<VendorProductCreatedEvent>
{
    public async Task Handle(
        VendorProductCreatedEvent notification,
        CancellationToken cancellationToken
    )
    {
        var vendorExists =
            await vendorRepository.GetById(VendorId.From(notification.VendorId), cancellationToken)
            ?? throw new BusinessRuleException($"Vendor {notification.VendorId}, does not exists");

        var existingVendorProduct = await vendorProductRepository.GetBySkuAsync(
            Text.From(notification.VendorProduct.Sku),
            cancellationToken
        );

        if (existingVendorProduct is null)
        {
            uow.AddApplicationEvent(
                new VendorProductMatchNotFoundViaSkuEvent(
                    vendorExists.Id,
                    notification.VendorProduct
                )
            );

            return;
        }

        var currentPrice = await priceRepository.GetCurrentPriceAsync(
            existingVendorProduct.VendorId,
            existingVendorProduct.ProductId,
            cancellationToken
        );

        var newPrice = notification.VendorProduct.Price.ToPriceAggregate(
            currentPrice.VendorId,
            currentPrice.ProductId,
            MeasurementUnitId.From(Guid.NewGuid()),
            UnitPrice.From(1m)
        );

        if (!currentPrice.IsSameAs(newPrice))
        {
            currentPrice.Expire();

            await priceRepository.CreateAsync(newPrice, cancellationToken);
        }
    }
}
