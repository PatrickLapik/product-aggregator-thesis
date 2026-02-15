using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class VendorProductRepository(AppDbContext context) : IVendorProductRepository
{
    public async Task<VendorProduct?> GetBySkuAsync(Text sku, CancellationToken cancellationToken)
    {
        var vendorProduct = await context.VendorProducts.FirstOrDefaultAsync(
            vp => vp.Sku == sku,
            cancellationToken
        );

        if (vendorProduct == null)
            return null;

        return vendorProduct;
    }

    public async Task<(VendorId, ProductId)> CreateAsync(
        VendorProduct vendorProduct,
        CancellationToken cancellationToken
    )
    {
        await context.VendorProducts.AddAsync(vendorProduct, cancellationToken);

        return (vendorProduct.VendorId, vendorProduct.ProductId);
    }

    public async Task<VendorProduct?> GetByVendorIdAndProductId(
        VendorId vendorId,
        ProductId productId,
        CancellationToken cancellationToken
    )
    {
        var vendorProduct = await context
            .VendorProducts.Where(vp => vp.ProductId == productId && vp.VendorId == vendorId)
            .FirstOrDefaultAsync(cancellationToken: cancellationToken);

        if (vendorProduct is null)
            return null;

        return vendorProduct;
    }

    public Task<List<VendorProduct>> GetByProductIdAsync(
        ProductId productId,
        CancellationToken cancellationToken
    )
    {
        var vendorProducts = context
            .VendorProducts.Where(vp => vp.ProductId == productId)
            .ToListAsync(cancellationToken: cancellationToken);

        return vendorProducts;
    }
}
