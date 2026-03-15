using Pgvector;
using ProductAggregator.Application.Events.VendorProducts.VendorProductMatchNotFoundViaEan;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.Abstractions.Services;

public interface IVendorProductMatchingService
{
    Task<ProductId?> FindMatchAsync(
        VendorProductMatchNotFoundViaEanEvent notification,
        CancellationToken cancellationToken
    );

    Task<Vector> GetVendorProductEmbeddingAsync(
        VendorProductMatchNotFoundViaEanEvent notification,
        CancellationToken cancellationToken
    );
}
