using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class ProductMediaRepository(AppDbContext context) : IProductMediaRepository
{
    public async Task<MediaId> CreateAsync(
        Media media,
        ProductId productId,
        CancellationToken cancellationToken = default
    )
    {
        await context
            .Set<ProductMediaEF>()
            .AddAsync(
                new ProductMediaEF { MediaId = media.Id, ProductId = productId },
                cancellationToken
            );

        await context.AddAsync(media, cancellationToken);

        return media.Id;
    }

    public async Task<Media?> GetByIdAsync(
        MediaId mediaId,
        CancellationToken cancellationToken = default
    )
    {
        var media = await context.Media.FirstOrDefaultAsync(
            m => m.Id == mediaId,
            cancellationToken
        );

        return media;
    }

    public Task<List<Media>> GetByProductIdAsync(
        ProductId productId,
        CancellationToken cancellationToken = default
    )
    {
        var media = context
            .Set<ProductMediaEF>()
            .Where(pm => pm.ProductId == productId)
            .Join(context.Media, pm => pm.MediaId, m => m.Id, (pm, m) => m)
            .ToListAsync(cancellationToken);

        return media;
    }
}
