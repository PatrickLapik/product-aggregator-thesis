using Vogen;

namespace ProductAggregator.Domain.Entities.MeasurementUnitAggregate;

[ValueObject<Guid>]
public partial struct MeasurementUnitId
{
    private static Validation Validate(Guid value) =>
        value == Guid.Empty
            ? Validation.Invalid("MeasurementUnitId cannot be a default value")
            : Validation.Ok;
}
