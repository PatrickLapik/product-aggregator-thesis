using MediatR;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Common;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;
using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.VolumeAggregate;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create;

public class CreateVendorProductHandler(
    IVendorProductRepository vendorProductRepository,
    IProductRepository productRepository,
    IEmbeddingService embeddingService,
    IContextProviderService contextProviderService,
    IReasoningService<
        VendorProductMatchingData,
        VendorProductMatchResponse
        >
        reasoningService
    ) : IRequestHandler<CreateVendorProductCommand>
{
    public async Task Handle(CreateVendorProductCommand command, CancellationToken cancellationToken)
    {
        var existingVendorProduct = await vendorProductRepository
            .GetBySkuAsync(command.VendorProduct.Sku, cancellationToken);
        
        if (existingVendorProduct != null)
        {
            // Update price here and early return
        }
        
        Product? existingProduct = null;
        
        var ean = command.VendorProduct.Product?.Ean;
        
        if (ean != null)
            existingProduct = await productRepository
                .GetByEanAsync(ean, cancellationToken);
        
        var embedding = await embeddingService
            .GenerateEmbeddingAsync(command.VendorProduct.ToEmbeddingFormat(), cancellationToken);
        
        if (existingProduct == null)
        {
            CreateVendorProductModelWithEmbedding searchable = new(
                command.VendorProduct,
                new Pgvector.Vector(embedding)               
            );

            var canditates = await contextProviderService
                .GetSimilarVendorProductsAsync(searchable, cancellationToken);
            
            VendorProductMatchingData data = new()
            {
                Target = command.VendorProduct,
                Canditates = canditates 
            };
            
            var match = await reasoningService.DecideMatchAsync(data, cancellationToken);
            
            if (match.ProductId.HasValue)
                existingProduct = await productRepository
                    .GetById(match.ProductId.Value, cancellationToken);
        }
        
        if (existingProduct == null)
        {
            var product = command.VendorProduct.ToProductAggregate();

            await productRepository.CreateAsync(product, cancellationToken);
            existingProduct = product;
        }
        
        // Creation pipeline here if not found even with AI
        // Create product, add categories, upload new media to R2, add vendor product, price
    }
}