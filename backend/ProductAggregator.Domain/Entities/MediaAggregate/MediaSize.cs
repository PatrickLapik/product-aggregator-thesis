using Vogen;

namespace ProductAggregator.Domain.Entities.MediaAggregate;

[ValueObject<long>]
public readonly partial struct MediaSize
{
    public static MediaSize? From(long? size)
    {
        throw new NotImplementedException();
    }

    private static Validation Validate(long input) =>
        input <= 0 ? Validation.Invalid("MediaSize cannot be negative or zero") : Validation.Ok;
}
