using Vogen;

[ValueObject<string>]
public partial struct VolumeUnit
{
    private static readonly HashSet<string> ValidUnits = ["ml", "g"];

    private static Validation Validate(string unit)
    {
        if (string.IsNullOrWhiteSpace(unit))
            return Validation.Invalid("Volume unit cannot be empty");

        if (!ValidUnits.Contains(unit.Trim().ToLowerInvariant()))
            return Validation.Invalid(
                $"Volume unit is not valid, supported units are: {string.Join(", ", ValidUnits)}"
            );

        return Validation.Ok;
    }

    private static string NormalizeInput(string unit) => unit.Trim().ToLowerInvariant();
}
