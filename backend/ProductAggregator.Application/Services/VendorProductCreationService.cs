using Pgvector;
using Microsoft.Extensions.AI;
using ProductAggregator.Application.Abstractions.Services;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Application.IntegrationEvents.Media;
using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Domain.Common;

namespace ProductAggregator.Application.Services;

public class VendorProductCreationService(
    IProductRepository productRepository,
    IVendorProductRepository vendorProductRepository,
    IPriceRepository priceRepository,
    IProductMediaRepository productMediaRepository,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    IUnitOfWork uow
) : IVendorProductCreationService
{
    public async Task CreateVendorProductAsync(
        VendorId vendorId, 
        ProductId? productId, 
        VendorProductModel model, 
        CancellationToken cancellationToken = default)
    {
        var embedding = await embeddingGenerator
            .GenerateAsync(model.ToEmbeddingFormat(), cancellationToken: cancellationToken);

        await CreateVendorProductAsync(vendorId, productId, model, embedding.ToPgVector(), cancellationToken);
    }
    
    public async Task CreateVendorProductAsync(
        VendorId vendorId, 
        ProductId? productId, 
        VendorProductModel model,
        Vector embedding,
        CancellationToken cancellationToken = default)
    {
        if (productId is null) 
        {
            productId = ProductId.From(Guid.NewGuid());
            
            var product = model.Product.ToProductAggregate(productId);
            
            await productRepository.CreateAsync(product, cancellationToken);
        }
        
        if (model.Product.Media is not null)
        {
            var media = await productRepository.GetMediaAsync((ProductId)productId, cancellationToken);
            
            if (media?.Count is null or 0)
            {
                var newMedia = model.Product.Media.ToMediaAggregate((ProductId)productId);
                
                await productMediaRepository
                    .CreateAsync(newMedia, (ProductId)productId, cancellationToken);

                uow.AddIntegrationEvent(
                    new ProductMediaRequestedForUploadIntegrationEvent(newMedia, (ProductId)productId, model.Product.Media.Url)
                );
            }
        } 

        var vendorProduct = model
            .ToVendorProductAggregate(vendorId, productId.Value, embedding);

        var price = model
            .Price.ToPriceAggregate(vendorId, productId.Value);

        await vendorProductRepository.CreateAsync(vendorProduct, cancellationToken);

        await priceRepository.CreateAsync(price, cancellationToken);
    }
}