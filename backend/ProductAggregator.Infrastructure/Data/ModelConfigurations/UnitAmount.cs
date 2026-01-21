using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.UnitAmountAggregate;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class UnitAmountTypeConfiguration : IEntityTypeConfiguration<UnitAmount>
{
    public void Configure(EntityTypeBuilder<UnitAmount> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.ProductId).IsRequired();

        builder.Property(u => u.MeasurementUnitId).IsRequired();

        builder.Property(u => u.Amount).HasDefaultValue(null);
    }
}
