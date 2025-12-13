using FluentValidation;
using ProductAggregator.Application.Extensions.Validators;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create;

public class CreateVendorProductCommandValidator : AbstractValidator<CreateVendorProductCommand>
{
    public CreateVendorProductCommandValidator()
    {
        RuleFor(x => x.VendorId)
            .NotEmpty()
            .WithMessage("VendorId must set to non-default value");

        RuleFor(x => x.VendorProduct)
            .NotNull()
            .SetValidator(new CreateVendorProductModelValidator());
    }

    private sealed class CreateVendorProductModelValidator : AbstractValidator<CreateVendorProductModel>
    {
        public CreateVendorProductModelValidator()
        {
            RuleFor(x => x.Url)
                .NotEmpty()
                .WithMessage("Url is required");
            
            RuleForEach(x => new[] { x.Sku, x.Title, x.Description })
                .OptionalNotEmpty()
                .WithMessage("{PropertyName} cannot be empty if provided");
            
            When(x => x.Product is not null, () =>
            {
                RuleFor(x => x.Product!)
                    .SetValidator(new ProductModelValidator());
            });
        }
    }

    private sealed class ProductModelValidator : AbstractValidator<ProductModel>
    {
        public ProductModelValidator()
        {
            RuleFor(x => x.Ean)
                .OptionalNotEmpty()
                .WithMessage("EAN cannot be empty if provided")
                .Length(13)
                .WithMessage("EAN must be 13 digits long")
                .Must(HaveValidChecksum)
                .WithMessage("EAN must have a valid checksum");

            // When(x => x.Volume is not null, () =>
            // {
            //     RuleFor(x => x.Volume!)
            //         .SetValidator(new ProductVolumeModelValidator());
            // });

            // When(x => x.Nutrition is not null, () =>
            // {
            //     RuleFor(x => x.Nutrition!)
            //         .SetValidator(new ProductNutritionModelValidator());
            // });
        }
    }

    // private sealed class ProductVolumeModelValidator : AbstractValidator<ProductVolumeModel>
    // {
    //     public ProductVolumeModelValidator()
    //     {
    //         When(x => x.Amount.HasValue, () =>
    //         {
    //             RuleFor(x => x.Amount!.Value)
    //                 .Custom((amount, context) =>
    //                 {
    //                     if (!VolumeAmount.TryValidate(amount, out var errorMessage))
    //                         context.AddFailure(errorMessage ?? "Volume is invalid");
    //                 });
    //         });

    //         When(x => x.NormalizedAmount.HasValue, () =>
    //         {
    //             RuleFor(x => x.NormalizedAmount!.Value)
    //                 .Custom((amount, context) =>
    //                 {
    //                     if (!VolumeAmount.TryValidate(amount, out var errorMessage))
    //                         context.AddFailure(errorMessage ?? "Volume is invalid");
    //                 });
    //         });

    //         When(x => !string.IsNullOrWhiteSpace(x.NormalizedUnit), () =>
    //         {
    //             RuleFor(x => x.NormalizedUnit!)
    //                 .Custom((unit, context) =>
    //                 {
    //                     if (!VolumeUnit.TryValidate(unit, out var errorMessage))
    //                         context.AddFailure(errorMessage ?? "Volume unit is invalid");
    //                 });
    //         });
    //     }

    //     private static bool HaveBothNormalizedFieldsOrNone(ProductVolumeModel model)
    //     {
    //         var hasAmount = model.NormalizedAmount.HasValue;
    //         var hasUnit = !string.IsNullOrWhiteSpace(model.NormalizedUnit);
    //         return hasAmount == hasUnit;
    //     }
    // }

    // private sealed class ProductNutritionModelValidator : AbstractValidator<ProductNutritionModel>
    // {
    //     public ProductNutritionModelValidator()
    //     {
    //         When(x => x.Fat.HasValue, () => AddRule(x => x.Fat!.Value));
    //         When(x => x.SaturatedFat.HasValue, () => AddRule(x => x.SaturatedFat!.Value));
    //         When(x => x.Carbohydrates.HasValue, () => AddRule(x => x.Carbohydrates!.Value));
    //         When(x => x.Sugars.HasValue, () => AddRule(x => x.Sugars!.Value));
    //         When(x => x.Fiber.HasValue, () => AddRule(x => x.Fiber!.Value));
    //         When(x => x.Proteins.HasValue, () => AddRule(x => x.Proteins!.Value));
    //         When(x => x.Salt.HasValue, () => AddRule(x => x.Salt!.Value));
    //         When(x => x.Sodium.HasValue, () => AddRule(x => x.Sodium!.Value));
    //         When(x => x.Alcohol.HasValue, () => AddRule(x => x.Alcohol!.Value));
    //         When(x => x.Calories.HasValue, () => AddRule(x => x.Calories!.Value));
    //     }

    //     private void AddRule(System.Linq.Expressions.Expression<Func<ProductNutritionModel, double>> selector)
    //     {
    //         RuleFor(selector)
    //             .Custom((amount, context) =>
    //             {
    //                 if (!NutrientAmount.TryValidate(amount, out var errorMessage))
    //                     context.AddFailure(errorMessage ?? "Nutrient amount is invalid");
    //             });
    //     }
    // }

    private static bool HaveValidChecksum(string? ean)
    {
        if (string.IsNullOrWhiteSpace(ean) || ean.Length != 13)
            return false;

        return Ean.IsValidChecksum(ean);
    }
}
