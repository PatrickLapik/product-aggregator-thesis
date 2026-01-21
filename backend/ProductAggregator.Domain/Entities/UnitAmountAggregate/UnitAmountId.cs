using Vogen;

namespace ProductAggregator.Domain.Entities.UnitAmountAggregate;

[ValueObject<Guid>]
public partial struct UnitAmountId
{
    private static Validation Validate(Guid value) =>
        value == Guid.Empty
            ? Validation.Invalid("UnitAmountId cannot be a default value")
            : Validation.Ok;
}
