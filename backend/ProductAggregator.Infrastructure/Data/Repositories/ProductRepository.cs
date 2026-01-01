using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;
using Microsoft.EntityFrameworkCore;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class ProductRepository(AppDbContext context)
: IProductRepository
{
    public async Task<ProductId> CreateAsync(Product product, CancellationToken cancellationToken)
    {
        await context.AddAsync(product, cancellationToken);

        return product.Id;
    }

    public async Task<Product?> GetByEanAsync(string ean, CancellationToken cancellationToken)
    {
        var eanVo = Ean.From(ean);

        var product = await context.Products
            .FirstOrDefaultAsync(p => p.Ean == eanVo, cancellationToken);

        if (product == null)
            return null;

        return product;
    }

    public async Task<Product?> GetById(ProductId id, CancellationToken cancellationToken)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
            return null;

        return product;
    }
}