using MediatR;
using ProductAggregator.Application.Abstractions.Services;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;

namespace ProductAggregator.Application.IntegrationEvents.VendorProduct.Handlers;

public class VendorProductMatchNotFoundViaSkuHandler(
    IUnitOfWork uow,
    IProductRepository productRepository,
    IVendorProductCreationService vendorProductCreationService
) : INotificationHandler<VendorProductMatchNotFoundViaSkuIntegrationEvent>
{
    public async Task Handle(VendorProductMatchNotFoundViaSkuIntegrationEvent notification, CancellationToken cancellationToken)
    {
        var ean = notification.Model.Product?.Ean;

        var existingProduct = ean == null ? null : await productRepository
            .GetByEanAsync(ean, cancellationToken);
        
        if (existingProduct is null)
        {
            uow.AddIntegrationEvent(
                new VendorProductMatchNotFoundViaEanIntegrationEvent(notification.VendorId, notification.Model)
            );
            
            await uow.SaveChangesAsync(cancellationToken);
            
            return;
        }
        
        await vendorProductCreationService.CreateVendorProductAsync(
            notification.VendorId,
            existingProduct.Id,
            notification.Model,
            cancellationToken
        );
    }
}