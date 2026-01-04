using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Infrastructure.Data.Extensions;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class MediaTypeConfig : IEntityTypeConfiguration<Media>
{
    public void Configure(EntityTypeBuilder<Media> builder)
    {
        builder
            .Property(e => e.Key)
            .IsRequired();
        
        builder
            .Property(e => e.Name)
            .IsRequired();
        
        builder
            .Property(e => e.Size)
            .IsRequired();

        builder.HasShadowTimestamps();
    } 
}