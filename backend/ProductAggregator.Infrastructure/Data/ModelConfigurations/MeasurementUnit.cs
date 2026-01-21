using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;
using ProductAggregator.Domain.Entities.UnitAmountAggregate;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

public class MeasurementUnitTypeConfiguration : IEntityTypeConfiguration<MeasurementUnit>
{
    public void Configure(EntityTypeBuilder<MeasurementUnit> builder)
    {
        builder.Property(m => m.Unit).IsRequired();

        builder.Property(m => m.BaseUnit).IsRequired();

        builder.Property(m => m.ConversionFactor).HasColumnType("decimal(18,10)").IsRequired();

        builder.HasIndex(m => new { m.Unit, m.BaseUnit }).IsUnique();

        builder.HasMany<UnitAmount>().WithOne().HasForeignKey(m => m.MeasurementUnitId);

        builder.HasData(
            new
            {
                Id = MeasurementUnitId.From(Guid.Parse("10000000-0000-0000-0000-000000000001")),
                Unit = Unit.From("g"),
                BaseUnit = BaseUnit.From("kg"),
                ConversionFactor = ConversionFactor.From(0.001m),
            },
            new
            {
                Id = MeasurementUnitId.From(Guid.Parse("10000000-0000-0000-0000-000000000002")),
                Unit = Unit.From("mg"),
                BaseUnit = BaseUnit.From("kg"),
                ConversionFactor = ConversionFactor.From(0.000001m),
            },
            new
            {
                Id = MeasurementUnitId.From(Guid.Parse("10000000-0000-0000-0000-000000000003")),
                Unit = Unit.From("t"),
                BaseUnit = BaseUnit.From("kg"),
                ConversionFactor = ConversionFactor.From(1000m),
            },
            new
            {
                Id = MeasurementUnitId.From(Guid.Parse("10000000-0000-0000-0000-000000000004")),
                Unit = Unit.From("kg"),
                BaseUnit = BaseUnit.From("kg"),
                ConversionFactor = ConversionFactor.From(1m),
            },
            new
            {
                Id = MeasurementUnitId.From(Guid.Parse("20000000-0000-0000-0000-000000000001")),
                Unit = Unit.From("ml"),
                BaseUnit = BaseUnit.From("l"),
                ConversionFactor = ConversionFactor.From(0.001m),
            },
            new
            {
                Id = MeasurementUnitId.From(Guid.Parse("20000000-0000-0000-0000-000000000002")),
                Unit = Unit.From("l"),
                BaseUnit = BaseUnit.From("l"),
                ConversionFactor = ConversionFactor.From(1m),
            },
            new
            {
                Id = MeasurementUnitId.From(Guid.Parse("20000000-0000-0000-0000-000000000003")),
                Unit = Unit.From("dl"),
                BaseUnit = BaseUnit.From("l"),
                ConversionFactor = ConversionFactor.From(0.1m),
            },
            new
            {
                Id = MeasurementUnitId.From(Guid.Parse("20000000-0000-0000-0000-000000000004")),
                Unit = Unit.From("cl"),
                BaseUnit = BaseUnit.From("l"),
                ConversionFactor = ConversionFactor.From(0.01m),
            },
            new
            {
                Id = MeasurementUnitId.From(Guid.Parse("30000000-0000-0000-0000-000000000001")),
                Unit = Unit.From("tk"),
                BaseUnit = BaseUnit.From("tk"),
                ConversionFactor = ConversionFactor.From(1m),
            }
        );
    }
}
