using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Domain.Abstractions.Repositories;

public interface IProductRepository
{
    public Task<ProductId> CreateAsync(
        Product product,
        CancellationToken cancellationToken = default
    );
    public Task<Product?> GetByEanAsync(string ean, CancellationToken cancellationToken = default);
    Task<Product?> GetById(ProductId productId, CancellationToken cancellationToken = default);
    Task<List<Media>?> GetMediaAsync(
        ProductId productId,
        CancellationToken cancellationToken = default
    );

    Task<bool> ShouldGoForMatching(CancellationToken cancellation = default);
}
