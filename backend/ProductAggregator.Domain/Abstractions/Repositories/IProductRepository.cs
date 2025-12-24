using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Domain.Abstractions.Repositories;

public interface IProductRepository
{
    public Task<ProductId> CreateAsync(Product product, CancellationToken cancellationToken = default);
    public Task<Product?> GetByEanAsync(string ean, CancellationToken cancellationToken = default);
}