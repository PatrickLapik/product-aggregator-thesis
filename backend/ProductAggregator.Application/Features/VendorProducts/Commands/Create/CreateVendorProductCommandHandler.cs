using MediatR;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create;

public class CreateVendorProductHandler(
    IVendorProductRepository vendorProductRepository,
    IProductRepository productRepository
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
        {
            existingProduct = await productRepository
                .GetByEanAsync(ean, cancellationToken);
        }
        
        if (existingProduct == null)
        {
            // Find with AI an existing product
        }
        
        // Creation pipeline here if not found even with AI
        // Create product, add categories, upload new media to R2, add vendor product, price
    }
}