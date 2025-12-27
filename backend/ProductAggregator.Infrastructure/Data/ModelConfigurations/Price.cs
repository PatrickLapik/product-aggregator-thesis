using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Infrastructure.Data.Entities;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class PriceEFTypeConfiguration : IEntityTypeConfiguration<PriceEF>
{
    public void Configure(EntityTypeBuilder<PriceEF> builder)
    {
        builder
            .HasKey(p => p.Id);

        builder
            .HasOne(p => p.VendorProduct)
            .WithMany(vp => vp.Prices)
            .HasForeignKey(p => new { p.VendorId, p.ProductId });

        builder
            .Property(p => p.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder
            .Property(b => b.PriceMultiplier)
            .HasColumnType("decimal(5,4)");

        builder
            .HasIndex(p => new { p.VendorId, p.ProductId })
            .HasFilter("\"ValidTo\" IS NULL")
            .IsUnique();
    }
}