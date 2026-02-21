using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Microsoft.Extensions.Options;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class ProductRepository(AppDbContext context, IOptions<List<string>> opts)
    : IProductRepository
{
    private readonly List<string> VendorsWithoutEan = opts.Value;

    public async Task<ProductId> CreateAsync(Product product, CancellationToken cancellationToken)
    {
        await context.AddAsync(product, cancellationToken);

        return product.Id;
    }

    public async Task<Product?> GetByEanAsync(string ean, CancellationToken cancellationToken)
    {
        var eanVo = Ean.From(ean);

        var product = await context.Products.FirstOrDefaultAsync(
            p => p.Ean == eanVo,
            cancellationToken
        );

        if (product == null)
            return null;

        return product;
    }

    public async Task<Product?> GetById(ProductId id, CancellationToken cancellationToken)
    {
        var product = await context
            .Products.Include(p => p.Nutrition)
            .Include(p => p.UnitAmount)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
            return null;

        return product;
    }

    public async Task<List<Media>?> GetMediaAsync(
        ProductId productId,
        CancellationToken cancellationToken = default
    )
    {
        var mediaIds = await context
            .Set<ProductMediaEF>()
            .Where(pm => pm.ProductId == productId)
            .Select(pm => pm.MediaId)
            .ToListAsync(cancellationToken);

        if (mediaIds.Count == 0)
            return null;

        var media = await context
            .Media.Where(m => mediaIds.Contains(m.Id))
            .ToListAsync(cancellationToken);

        return media;
    }

    public async Task<bool> ShouldGoForMatching(CancellationToken cancellation = default)
    {
        var convertedVendors = VendorsWithoutEan.Select(VendorName.From).Distinct();

        var vendorsWithProductsCount = await context
            .Vendors.Where(v => convertedVendors.Contains(v.Name))
            .Join(context.VendorProducts, v => v.Id, vp => vp.VendorId, (v, vp) => v.Id)
            .Distinct()
            .CountAsync(cancellation);

        return vendorsWithProductsCount > 0;
    }
}
