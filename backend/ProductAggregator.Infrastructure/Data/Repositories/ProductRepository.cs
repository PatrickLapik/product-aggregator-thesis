using ProductAggregator.Infrastructure.Mappers;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class ProductRepository(AppDbContext context, ProductMapper mapper) : IProductRepository
{
    public async Task<ProductId> CreateAsync(Product product, CancellationToken cancellationToken)
    {
        var productEF = mapper.ToEF(product);

        await context.AddAsync(productEF, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}