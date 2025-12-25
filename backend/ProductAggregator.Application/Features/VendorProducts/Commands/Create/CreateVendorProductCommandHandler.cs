using MediatR;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Domain.Abstractions.AI;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create;

public class CreateVendorProductHandler(
    IVendorProductRepository vendorProductRepository,
    IProductRepository productRepository,
    IEmbeddingService embeddingService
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
            // Find similar vendorproducts
            // Find with AI an existing product
        }
        
        // Creation pipeline here if not found even with AI
        // Create product, add categories, upload new media to R2, add vendor product, price
    }
}