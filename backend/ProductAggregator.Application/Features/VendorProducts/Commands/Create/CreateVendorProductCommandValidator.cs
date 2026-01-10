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
            .SetValidator(new VendorProductModelValidator());
    }

    public sealed class VendorProductModelValidator : AbstractValidator<VendorProductModel>
    {
        public VendorProductModelValidator()
        {
            RuleFor(x => x.Url)
                .NotEmpty()
                .WithMessage("Url is required");

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Title cannot be empty if provided")
                .ValidateWhenNotNull();

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Description cannot be empty if provided")
                .ValidateWhenNotNull();
            
            RuleFor(x => x.Sku)
                .NotEmpty()
                .WithMessage("SKU is required");
            
            RuleFor(x => x.Price)
                .SetValidator(new PriceModelValidator());

            RuleFor(x => x.Product)
                .SetValidator(new ProductModelValidator());
        }
    }
    
    public sealed class PriceModelValidator : AbstractValidator<PriceModel>
    {
        public PriceModelValidator()
        {
            RuleFor(x => x.Amount)
                .NotEmpty()
                .WithMessage("Amount cannot be empty")
                .GreaterThan(0)
                .WithMessage("Amount cannot be negative or 0");

            RuleFor(x => x.PriceMulitplier)
                .NotEmpty()
                .WithMessage("PriceMultiplier cannot be empty")
                .ExclusiveBetween(0m, 1m)
                .WithMessage("PriceMultiplier must be between 0 to 1");
            
            RuleFor(x => x.PriceType)
                .IsInEnum()
                .WithMessage("Price Type must contain the value from enum");
        }
    }

    public sealed class ProductModelValidator : AbstractValidator<ProductModel>
    {
        public ProductModelValidator()
        {
            RuleFor(x => x.Ean)
                .NotEmpty()
                .WithMessage("EAN cannot be empty if provided")
                .Length(13)
                .WithMessage("EAN must be 13 digits long")
                .Must(Ean.IsValidChecksum)
                .WithMessage("EAN must have a valid checksum")
                .ValidateWhenNotNull();
            
            RuleFor(x => x.Media!)
                .SetValidator(new ProductMediaModelValidator())
                .ValidateWhenNotNull();

            RuleFor(x => x.Volume!)
                .SetValidator(new ProductVolumeModelValidator())
                .ValidateWhenNotNull();

            RuleFor(x => x.Nutrition!)
                .SetValidator(new ProductNutritionModelValidator())
                .ValidateWhenNotNull();

        }
    }

    public sealed class ProductMediaModelValidator : AbstractValidator<ProductMediaModel>
    {
        public ProductMediaModelValidator()
        {
            RuleFor(x => x.Url)     
                .NotEmpty()
                .WithMessage("Url must not be empty when provided");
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
