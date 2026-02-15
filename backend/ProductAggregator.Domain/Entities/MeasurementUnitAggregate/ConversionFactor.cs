using Vogen;

namespace ProductAggregator.Domain.Entities.MeasurementUnitAggregate;

[ValueObject<decimal>]
public partial struct ConversionFactor
{
    private static Validation Validate(decimal value) =>
        value <= 0
            ? Validation.Invalid("Conversion factor must be lower than zero")
            : Validation.Ok;
}
