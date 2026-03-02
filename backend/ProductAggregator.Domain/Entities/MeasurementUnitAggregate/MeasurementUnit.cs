using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Domain.Entities.MeasurementUnitAggregate;

public class MeasurementUnit : AggregateRoot
{
    private MeasurementUnit() { }

    public MeasurementUnit(
        MeasurementUnitId id,
        Unit unit,
        BaseUnit baseUnit,
        ConversionFactor conversionFactor
    )
    {
        Id = id;
        Unit = unit;
        BaseUnit = baseUnit;
        ConversionFactor = conversionFactor;
    }

    public MeasurementUnitId Id { get; private set; }
    public Unit Unit { get; private set; }
    public BaseUnit BaseUnit { get; private set; }
    public ConversionFactor ConversionFactor { get; private set; }

    public MeasurementUnit UpdateConversionFactor(ConversionFactor newFactor)
    {
        ConversionFactor = newFactor;
        return this;
    }

    public bool DoesSupportFractionalQuantities()
    {
        return BaseUnit.Value == "kg";
    }
}
