using ProductAggregator.Domain.Entities.MediaAggregate;

namespace ProductAggregator.Domain.Abstractions.Repositories;

public interface IMediaRepository
{
    Task<MediaId> CreateAsync(Media media, CancellationToken cancellationToken = default); 
}