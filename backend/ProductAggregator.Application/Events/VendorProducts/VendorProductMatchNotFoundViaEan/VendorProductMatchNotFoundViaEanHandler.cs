using MediatR;
using ProductAggregator.Application.Abstractions.Services;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.ProductAggregate;
using DomainUnit = ProductAggregator.Domain.Entities.MeasurementUnitAggregate.Unit;

namespace ProductAggregator.Application.Events.VendorProducts.VendorProductMatchNotFoundViaEan;

public class VendorProductMatchNotFoundViaEanHandler(
    IProductRepository productRepository,
    IVendorProductRepository vendorProductRepository,
    IVendorProductCreationService vendorProductCreationService,
    IMeasurementUnitRepository measurementUnitRepository,
    IVendorProductMatchingService vendorProductMatchingService
) : INotificationHandler<VendorProductMatchNotFoundViaEanEvent>
{
    public async Task Handle(
        VendorProductMatchNotFoundViaEanEvent notification,
        CancellationToken cancellationToken
    )
    {
        await Validate(notification, cancellationToken);

        var possibleProductId = await vendorProductMatchingService.FindMatchAsync(
            notification,
            cancellationToken
        );

        var existingProduct = possibleProductId.HasValue
            ? await productRepository.GetById(possibleProductId.Value, cancellationToken)
            : null;

        var embedding = await vendorProductMatchingService.GetVendorProductEmbeddingAsync(
            notification,
            cancellationToken
        );

        await vendorProductCreationService.CreateVendorProductAsync(
            notification.VendorId,
            existingProduct?.Id,
            notification.Model,
            embedding,
            cancellationToken
        );
    }

    private async Task Validate(
        VendorProductMatchNotFoundViaEanEvent notification,
        CancellationToken cancellationToken
    )
    {
        var productId = ProductId.From(Guid.NewGuid());

        var unit = DomainUnit.From(notification.Model.Product.UnitAmount.MeasurementUnit);

        var measurementUnit =
            await measurementUnitRepository.GetByUnitAsync(unit, cancellationToken)
            ?? throw new BusinessRuleException($"No specified unit found {unit.Value}");

        notification.Model.Product.ToProductAggregate(productId, measurementUnit.Id);

        var existingVendorProduct = await vendorProductRepository.GetBySkuAsync(
            Text.From(notification.Model.Sku),
            cancellationToken
        );

        if (existingVendorProduct is not null)
            throw new InvalidOperationException(
                $"Vendor product with SKU {notification.Model.Sku} already exists for vendor {notification.VendorId}"
            );
    }
}
