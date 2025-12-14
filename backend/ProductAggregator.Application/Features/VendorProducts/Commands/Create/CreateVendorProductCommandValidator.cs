using System.Linq.Expressions;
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

    public sealed class CreateVendorProductModelValidator : AbstractValidator<CreateVendorProductModel>
    {
        public CreateVendorProductModelValidator()
        {
            RuleFor(x => x.Url)
                .NotEmpty()
                .WithMessage("Url is required");

            RuleFor(x => x.Title)
                .OptionalNotEmpty()
                .WithMessage("Title cannot be empty if provided");

            RuleFor(x => x.Description)
                .OptionalNotEmpty()
                .WithMessage("Description cannot be empty if provided");
            
            RuleFor(x => x.Sku)
                .OptionalNotEmpty()
                .WithMessage("SKU cannot be empty if provided");

            When(x => x.Product is not null, () =>
            {
                RuleFor(x => x.Product!)
                    .SetValidator(new ProductModelValidator());
            });
        }
    }

    public sealed class ProductModelValidator : AbstractValidator<ProductModel>
    {
        public ProductModelValidator()
        {
            RuleFor(x => x.Ean)
                .OptionalNotEmpty()
                .WithMessage("EAN cannot be empty if provided")
                .Length(13)
                .WithMessage("EAN must be 13 digits long")
                .Must(Ean.IsValidChecksum)
                .WithMessage("EAN must have a valid checksum");

            When(x => x.Volume is not null, () =>
            {
                RuleFor(x => x.Volume!)
                    .SetValidator(new ProductVolumeModelValidator());
            });

            When(x => x.Nutrition is not null, () =>
            {
                RuleFor(x => x.Nutrition!)
                    .SetValidator(new ProductNutritionModelValidator());
            });
        }
    }

    public sealed class ProductVolumeModelValidator : AbstractValidator<ProductVolumeModel>
    {
        public ProductVolumeModelValidator()
        {
            RuleFor(x => x.Amount)
                .Must((model, amount) =>
                    (!amount.HasValue && string.IsNullOrWhiteSpace(model.Unit)) ||
                    (amount.HasValue && !string.IsNullOrWhiteSpace(model.Unit) && amount > 0))
                .WithMessage("Amount must be greater than zero when unit is provided");

            RuleFor(x => x.Unit)
                .Must((model, unit) =>
                    (string.IsNullOrWhiteSpace(unit) && !model.Amount.HasValue) ||
                    (!string.IsNullOrWhiteSpace(unit) && model.Amount.HasValue))
                .WithMessage("Unit is required when amount is provided");
        }
    }

    public sealed class ProductNutritionModelValidator : AbstractValidator<ProductNutritionModel>
    {
        public ProductNutritionModelValidator()
        {
            ApplyNonNegativeRule(
                x => x.Fat,
                x => x.SaturatedFat,
                x => x.Carbohydrates,
                x => x.Sugars,
                x => x.Fiber,
                x => x.Proteins,
                x => x.Salt,
                x => x.Sodium,
                x => x.Alcohol,
                x => x.Calories
            );
        }

        private void ApplyNonNegativeRule(
            params Expression<Func<ProductNutritionModel, double?>>[] selectors
        )
        {
            foreach (var selector in selectors)
            {
                RuleFor(selector)
                    .Must(v => v == null || v >= 0)
                    .WithMessage("{PropertyName} must be non-negative");
            }
        }
    }
}
