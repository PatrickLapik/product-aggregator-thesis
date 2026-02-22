using MediatR;
using ProductAggregator.Application.Events.VendorProducts.VendorProductMatchNotFoundViaSku;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.Events.VendorProducts.VendorProductRecieved;

public class VendorProductRecievedHandler(
    IUnitOfWork uow,
    IVendorProductRepository vendorProductRepository,
    IVendorRepository vendorRepository,
    IPriceRepository priceRepository,
    IProductRepository productRepository
) : INotificationHandler<VendorProductRecievedEvent>
{
    public async Task Handle(
        VendorProductRecievedEvent notification,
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

        var incomingVendorProduct = notification.VendorProduct.ToVendorProductAggregate(
            existingVendorProduct.VendorId,
            existingVendorProduct.ProductId,
            existingVendorProduct.Embedding
        );

        existingVendorProduct.UpdateMissingData(incomingVendorProduct);

        var product =
            await productRepository.GetById(existingVendorProduct.ProductId, cancellationToken)
            ?? throw new BusinessRuleException(
                $"Product {existingVendorProduct.ProductId}, does not exists"
            );

        var incomingProduct = notification.VendorProduct.Product.ToProductAggregate(
            product.Id,
            product.UnitAmount!.MeasurementUnitId
        );

        product.UpdateMissingData(incomingProduct);

        var currentPrice = await priceRepository.GetCurrentPriceAsync(
            existingVendorProduct.VendorId,
            existingVendorProduct.ProductId,
            cancellationToken
        );

        var newPrice = notification.VendorProduct.Price.ToPriceAggregate(
            currentPrice.VendorId,
            currentPrice.ProductId
        );

        if (!currentPrice.IsSameAs(newPrice))
        {
            currentPrice.Expire();

            await priceRepository.CreateAsync(newPrice, cancellationToken);
        }
    }
}
