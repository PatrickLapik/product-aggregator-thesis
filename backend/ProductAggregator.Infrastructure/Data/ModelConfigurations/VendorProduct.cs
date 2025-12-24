using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class VendroProductEFTypeConfiguration : IEntityTypeConfiguration<VendorProductEF>
{
    public void Configure(EntityTypeBuilder<VendorProductEF> builder)
    {
        builder
            .HasKey(e => new { e.VendorId,  e.ProductId });
        
        builder
            .HasOne(vp => vp.Vendor)
            .WithMany(v => v.VendorProducts)
            .HasForeignKey(vp => vp.VendorId);
        
        builder
            .HasOne(vp => vp.Product)
            .WithMany(p => p.VendorProducts)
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