using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class ProductVolumeEFTypeConfiguration : IEntityTypeConfiguration<ProductVolumeEf>
{
    public void Configure(EntityTypeBuilder<ProductVolumeEf> builder)
    {
    }
}