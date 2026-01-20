using Vogen;

namespace ProductAggregator.Domain.Entities.MeasurementUnitAggregate;

[ValueObject<string>]
public partial struct BaseUnit
{
    private static Validation Validate(string value) =>
        string.IsNullOrWhiteSpace(value)
            ? Validation.Invalid("Base unit cannot be empty")
            : Validation.Ok;

    private static string NormalizeInput(string value) => value.Trim().ToLower();
}
