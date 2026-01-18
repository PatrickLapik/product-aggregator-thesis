using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class ProductRepository(AppDbContext context) : IProductRepository
{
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
        var product = await context.Products.FirstOrDefaultAsync(
            p => p.Id == id,
            cancellationToken
        );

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
}
