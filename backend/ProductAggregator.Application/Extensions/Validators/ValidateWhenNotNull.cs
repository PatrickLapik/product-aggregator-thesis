using FluentValidation;

namespace ProductAggregator.Application.Extensions.Validators;

public static class ValidateWhenNotNullExtension
{
    public static IRuleBuilderOptions<T, TProperty> ValidateWhenNotNull<T, TProperty>(
        this IRuleBuilderOptions<T, TProperty> rule
    )
    {
        return rule.Configure(config =>
        {
            config.ApplyCondition(
                context =>
                {
                    var value = config.GetPropertyValue(context.InstanceToValidate);
                    return value is not null;
                },
                ApplyConditionTo.AllValidators
            );
        });
    }
}
