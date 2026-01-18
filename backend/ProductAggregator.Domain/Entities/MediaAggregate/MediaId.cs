using Vogen;

namespace ProductAggregator.Domain.Entities.MediaAggregate;

[ValueObject<Guid>]
public readonly partial struct MediaId
{
    private static Validation Validate(Guid value) =>
        value == Guid.Empty
            ? Validation.Invalid("MediaId cannot be a default value")
            : Validation.Ok;
}
