using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class PriceTypeConfiguration : IEntityTypeConfiguration<Price>
{
    public void Configure(EntityTypeBuilder<Price> builder)
    {
        builder
            .HasKey(p => p.Id);

        builder
            .HasOne<VendorProduct>()
            .WithMany()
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