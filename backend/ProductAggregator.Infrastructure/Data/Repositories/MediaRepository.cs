using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.MediaAggregate;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class MediaRepository(AppDbContext context) : IMediaRepository
{
    public async Task<MediaId> CreateAsync(Media media, CancellationToken cancellationToken = default)
    {
        await context.AddAsync(media, cancellationToken);
        return media.Id; 
    }
}