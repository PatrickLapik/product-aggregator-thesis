using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.MediaAggregate;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class MediaTypeConfig : IEntityTypeConfiguration<Media>
{
    public void Configure(EntityTypeBuilder<Media> builder)
    {
        builder
            .Property(e => e.Url)
            .IsRequired();
    } 
}