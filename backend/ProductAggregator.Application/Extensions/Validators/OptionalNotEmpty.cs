using FluentValidation;

namespace ProductAggregator.Application.Extensions.Validators;

public static class OptionalNotEmptyExtensions
{
    public static IRuleBuilderOptions<T, string?> OptionalNotEmpty<T>(
        this IRuleBuilder<T, string?> rule)
    {
        return rule
            .Must(s => s == null || !string.IsNullOrWhiteSpace(s));
    }
}
