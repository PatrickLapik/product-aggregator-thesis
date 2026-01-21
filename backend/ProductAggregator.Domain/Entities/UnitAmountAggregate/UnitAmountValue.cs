using Vogen;

namespace ProductAggregator.Domain.Entities.UnitAmountAggregate;

[ValueObject<decimal>]
public partial struct UnitAmountValue
{
    private static Validation Validate(decimal value) =>
        value < 0 ? Validation.Invalid("Unit amount must be non-negative") : Validation.Ok;
}
