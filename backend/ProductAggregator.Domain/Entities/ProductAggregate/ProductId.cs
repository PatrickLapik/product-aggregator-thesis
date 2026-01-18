using Vogen;

namespace ProductAggregator.Domain.Entities.ProductAggregate;

[ValueObject<Guid>]
public readonly partial struct ProductId
{
    private static Validation Validate(Guid guid) =>
        guid == Guid.Empty
            ? Validation.Invalid("ProductId must set to non-default value")
            : Validation.Ok;
}
