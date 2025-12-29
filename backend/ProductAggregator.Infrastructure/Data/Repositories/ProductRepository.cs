using ProductAggregator.Infrastructure.Mappers;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;
using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class ProductRepository(AppDbContext context, ProductMapper mapper, IUnitOfWork uow) 
: BaseRepository<Product>(uow), IProductRepository
{
    public async Task<ProductId> CreateAsync(Product product, CancellationToken cancellationToken)
    {
        var productEF = mapper.ToEF(product);

        await context.AddAsync(productEF, cancellationToken);
        
        return Track(product).Id;
    }

    public async Task<Product?> GetByEanAsync(string ean, CancellationToken cancellationToken)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(p => p.Ean == ean, cancellationToken);

        if (product == null)
            return null;

        return Track(mapper.ToAggregate(product));
    }

    public async Task<Product?> GetById(ProductId id, CancellationToken cancellationToken)
    {
        var product = await context.Products
            .FirstOrDefaultAsync(p => p.Id == id.Value, cancellationToken);

        if (product is null)
            return null;

        return Track(mapper.ToAggregate(product));
    }
}