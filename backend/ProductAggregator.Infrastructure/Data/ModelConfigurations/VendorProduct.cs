using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class VendroProductTypeConfiguration : IEntityTypeConfiguration<VendorProduct>
{
    public void Configure(EntityTypeBuilder<VendorProduct> builder)
    {
        builder
            .HasKey(e => new { e.VendorId,  e.ProductId });
        
        builder
            .HasOne<Vendor>()
            .WithMany()
            .HasForeignKey(vp => vp.VendorId);
        
        builder
            .HasOne<Product>()
            .WithMany()
            .HasForeignKey(vp => vp.ProductId);
        
        builder
            .HasIndex(e => e.Title)
            .HasMethod("gin")
            .HasOperators("gin_trgm_ops");
        
        builder
            .HasIndex(e => e.Description)
            .HasMethod("gin")
            .HasOperators("gin_trgm_ops");
        
        builder
            .Property(e => e.Embedding)
            .HasColumnType("vector(768)");
    } 
}