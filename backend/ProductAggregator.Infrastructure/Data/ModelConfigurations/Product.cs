using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class ProductEFTypeConfiguration : IEntityTypeConfiguration<ProductEF>
{
    public void Configure(EntityTypeBuilder<ProductEF> builder)
    {
        builder
            .Property(e => e.Ean) 
            .HasMaxLength(13)
            .IsRequired();
        
        builder
            .ComplexProperty(e => e.Meta, d => d.ToJson());

        builder
            .HasIndex(e => e.Ean)
            .IsUnique();
    } 
}