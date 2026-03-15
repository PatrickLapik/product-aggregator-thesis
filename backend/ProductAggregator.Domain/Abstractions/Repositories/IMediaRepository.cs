using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Domain.Abstractions.Repositories;

public interface IProductMediaRepository
{
    Task<MediaId> CreateAsync(
        Media media,
        ProductId productId,
        CancellationToken cancellationToken = default
    );
    Task<Media?> GetByIdAsync(MediaId mediaId, CancellationToken cancellationToken = default);

    Task<List<Media>> GetByProductIdAsync(
        ProductId productId,
        CancellationToken cancellationToken = default
    );
}
