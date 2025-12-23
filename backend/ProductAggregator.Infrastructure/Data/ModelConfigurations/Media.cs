using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class MediaEFTypeConfig : IEntityTypeConfiguration<MediaEF>
{
    public void Configure(EntityTypeBuilder<MediaEF> builder)
    {
        builder
            .Property(e => e.Url)
            .IsRequired();
    } 
}