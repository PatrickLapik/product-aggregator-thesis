using Vogen;

namespace ProductAggregator.Domain.Entities.MediaAggregate;

[ValueObject<int>]
public readonly partial struct MediaSize
{
    private static Validation Validate(int input) => input <= 0 ? Validation.Invalid("MediaSize cannot be negative or zero") : Validation.Ok;
}