using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class ProductMediaTypeConfig : IEntityTypeConfiguration<ProductMediaEF>
{
    public void Configure(EntityTypeBuilder<ProductMediaEF> builder)
    {
        builder
            .HasKey(e => new { e.ProductId, e.MediaId });
        
        builder
            .HasOne<Product>()
            .WithMany()
            .HasForeignKey(pm => pm.ProductId);
        
        builder
            .HasOne<Media>()
            .WithMany()
            .HasForeignKey(pm => pm.MediaId);
    }
}