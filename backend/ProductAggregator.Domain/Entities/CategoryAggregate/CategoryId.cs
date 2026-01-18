using Vogen;

namespace ProductAggregator.Domain.Entities.CategoryAggregate;

[ValueObject<Guid>]
public readonly partial struct CategoryId
{
    private static Validation Validate(Guid guid) =>
        guid == Guid.Empty
            ? Validation.Invalid("CategoryId must set to non-default value")
            : Validation.Ok;
}
