using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.UnitAmountAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;
using ProductAggregator.Infrastructure.Data.Extensions;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class PriceTypeConfiguration : IEntityTypeConfiguration<Price>
{
    public void Configure(EntityTypeBuilder<Price> builder)
    {
        builder.HasKey(p => p.Id);

        builder
            .HasOne<VendorProduct>()
            .WithMany()
            .HasForeignKey(p => new { p.VendorId, p.ProductId });

        builder.HasOne(p => p.UnitAmount).WithOne().HasForeignKey<UnitAmount>(p => p.PriceId);

        builder.Property(p => p.BaseAmount).HasColumnType("decimal(18,2)").IsRequired();

        builder.Property(b => b.DiscountMultiplier).HasColumnType("decimal(5,4)");

        builder
            .HasIndex(p => new { p.VendorId, p.ProductId })
            .HasFilter("\"ValidTo\" IS NULL")
            .IsUnique();

        builder.HasShadowTimestamps();
    }
}
