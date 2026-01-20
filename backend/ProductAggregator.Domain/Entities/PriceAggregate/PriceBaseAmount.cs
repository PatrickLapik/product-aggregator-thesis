using Vogen;

namespace ProductAggregator.Domain.Entities.PriceAggregate;

[ValueObject<decimal>]
public partial struct PriceBaseAmount
{
    private static Validation Validate(decimal value)
    {
        var maxDecimalPlaces = 2;

        if (value < 0m)
            return Validation.Invalid("PriceBaseAmount cannot be negative");

        if (decimal.Round(value, maxDecimalPlaces) != value)
            return Validation.Invalid(
                $"PriceBaseAmount cannot have more than {maxDecimalPlaces} decimal places"
            );

        return Validation.Ok;
    }
}
