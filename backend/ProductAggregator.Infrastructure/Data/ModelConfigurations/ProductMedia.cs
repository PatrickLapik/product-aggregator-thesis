using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class ProductMediaEFTypeConfiguration : IEntityTypeConfiguration<ProductMediaEF>
{
    public void Configure(EntityTypeBuilder<ProductMediaEF> builder)
    {
        builder
            .HasKey(e => new { e.ProductId, e.MediaId });
    } 
}