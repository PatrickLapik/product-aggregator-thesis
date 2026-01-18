using Vogen;

namespace ProductAggregator.Domain.Common;

[ValueObject<string>]
public readonly partial struct Text
{
    private static string NormalizeInput(string value) => value.Trim();
}
