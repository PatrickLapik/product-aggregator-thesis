using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class VendorProductRepository(AppDbContext context) 
    : IVendorProductRepository
{
    public async Task<VendorProduct?> GetBySkuAsync(string sku, CancellationToken cancellationToken)
    {
        var vendorProduct = await context.VendorProducts
            .FirstOrDefaultAsync(vp => vp.Sku != null && vp.Sku.Value == sku, cancellationToken);

        if (vendorProduct == null)
            return null;

        return vendorProduct;
    }
    
    public async Task<(VendorId, ProductId)> CreateAsync(VendorProduct vendorProduct, CancellationToken cancellationToken)
    {
        await context.VendorProducts.AddAsync(vendorProduct, cancellationToken);
        
        return (vendorProduct.VendorId, vendorProduct.ProductId);
    }
}