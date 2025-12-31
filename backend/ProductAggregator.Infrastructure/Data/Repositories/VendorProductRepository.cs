using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;
using ProductAggregator.Infrastructure.Mappers;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class VendorProductRepository(AppDbContext context, VendorProductMapper mapper) 
    : IVendorProductRepository
{
    public async Task<VendorProduct?> GetBySkuAsync(string sku, CancellationToken cancellationToken)
    {
        var vendorProductEF = await context.VendorProducts
            .FirstOrDefaultAsync(vp => vp.Sku == sku, cancellationToken);

        if (vendorProductEF == null)
            return null;

        return mapper.ToAggregate(vendorProductEF);
    }
    
    public async Task<(VendorId, ProductId)> CreateAsync(VendorProduct vendorProduct, CancellationToken cancellationToken)
    {
        var vendorProductEF = mapper.ToEF(vendorProduct);
        
        await context.VendorProducts.AddAsync(vendorProductEF, cancellationToken);
        
        return (vendorProduct.VendorId, vendorProduct.ProductId);
    }
}