using MediatR;
using Microsoft.Extensions.AI;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;

namespace ProductAggregator.Application.IntegrationEvents.VendorProduct.Handlers;

public class VendorProductMatchNotFoundViaSkuHandler(
    IUnitOfWork uow,
    IProductRepository productRepository,
    IVendorProductRepository vendorProductRepository,
    IPriceRepository priceRepository,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator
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
        
        var embedding = await embeddingGenerator
            .GenerateAsync(notification.Model.ToEmbeddingFormat(), cancellationToken: cancellationToken);
        
        var vendorProduct = notification.Model
            .ToVendorProductAggregate(notification.VendorId, existingProduct.Id, embedding.ToPgVector());
        
        var price = notification.Model
            .Price.ToPriceAggregate(notification.VendorId, existingProduct.Id);

        await vendorProductRepository.CreateAsync(vendorProduct, cancellationToken);
        
        await priceRepository.CreateAsync(price, cancellationToken);
        
        await uow.SaveChangesAsync(cancellationToken);
        
        return;
    }
}