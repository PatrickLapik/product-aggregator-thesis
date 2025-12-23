using ProductAggregator.Infrastructure.Data.Entities;
using ProductAggregator.Domain.Entities.MediaAggregate;
using Riok.Mapperly.Abstractions;

namespace ProductAggregator.Infrastructure.Mappers;

[Mapper]
public partial class MediaMapper
{
    public partial Media ToAggregate(MediaEF ef);
    public partial MediaEF ToEF(Media aggregate);
}