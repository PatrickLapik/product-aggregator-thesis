using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VolumeAggregate;
using ProductAggregator.Infrastructure.Data.Extensions;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class ProductTypeConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder
            .Property(e => e.Ean) 
            .HasMaxLength(13);

        builder
            .HasIndex(e => e.Ean)
            .IsUnique();
        
        builder
            .ComplexProperty(e => e.Meta, d => d.ToJson());
        
        builder
            .HasOne(p => p.Nutrition)
            .WithOne()
            .HasForeignKey<ProductNutrition>(n => n.ProductId);
            
        builder
            .HasOne(p => p.Volume)
            .WithOne()
            .HasForeignKey<ProductVolume>(v => v.ProductId);
        
        builder
            .HasMany<Media>()
            .WithMany()
            .UsingEntity("ProductMedia");
        
        builder
            .HasShadowTimestamps();
    } 
}