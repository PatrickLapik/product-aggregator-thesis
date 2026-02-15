using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.CategoryAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class ProductCategoryEFTypeConfig : IEntityTypeConfiguration<ProductCategoryEF>
{
    public void Configure(EntityTypeBuilder<ProductCategoryEF> builder)
    {
        builder.HasKey(e => new { e.ProductId, e.CategoryId });
        builder.HasOne<Product>().WithMany().HasForeignKey(pc => pc.ProductId);
        builder.HasOne<Category>().WithMany().HasForeignKey(pc => pc.CategoryId);
    }
}
