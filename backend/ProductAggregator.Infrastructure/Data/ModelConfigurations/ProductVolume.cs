using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.VolumeAggregate;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class ProductVolumeTypeConfiguration : IEntityTypeConfiguration<ProductVolume>
{
    public void Configure(EntityTypeBuilder<ProductVolume> builder)
    {
    }
}