using Vogen;

namespace ProductAggregator.Domain.Entities.PriceAggregate;

[ValueObject<Guid>]
public partial struct PriceId
{
    private static Validation Validate(Guid value) =>
        value == Guid.Empty
            ? Validation.Invalid("PriceId cannot be a default value")
            : Validation.Ok;
}
