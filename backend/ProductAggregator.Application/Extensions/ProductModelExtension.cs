using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VolumeAggregate;
using UnitsNet;

namespace ProductAggregator.Application.Extensions;

public static class ProductModelExtension
{ 
    public static Product ToProductAggregate(this ProductModel model, ProductId? productId = default)
    {
        productId ??= ProductId.From(Guid.NewGuid());
        var ean = model?.Ean;
        ProductNutrition? nutrition = null;
        ProductVolume? volume = null;
        ProductMeta? meta = null;

        if (model?.Nutrition is { } n)
        {
            var nutritionId = ProductNutritionId.From(Guid.NewGuid());
            nutrition = new ProductNutrition(
                nutritionId,
                productId.Value,
                n.Fat.HasValue ? NutrientAmount.From(n.Fat.Value) : null,
                n.SaturatedFat.HasValue ? NutrientAmount.From(n.SaturatedFat.Value) : null,
                n.Carbohydrates.HasValue ? NutrientAmount.From(n.Carbohydrates.Value) : null,
                n.Sugars.HasValue ? NutrientAmount.From(n.Sugars.Value) : null,
                n.Fiber.HasValue ? NutrientAmount.From(n.Fiber.Value) : null,
                n.Proteins.HasValue ? NutrientAmount.From(n.Proteins.Value) : null,
                n.Salt.HasValue ? NutrientAmount.From(n.Salt.Value) : null,
                n.Sodium.HasValue ? NutrientAmount.From(n.Sodium.Value) : null,
                n.Alcohol.HasValue ? NutrientAmount.From(n.Alcohol.Value) : null,
                n.Calories.HasValue ? NutrientAmount.From(n.Calories.Value) : null
            );
        }

        if (model?.Volume is { } v)
        {
            var volumeId = ProductVolumeId.From(Guid.NewGuid());
            
            (VolumeAmount? normalizedAmount, VolumeUnit? normalizedUnit) = v.Amount.HasValue && !string.IsNullOrWhiteSpace(v.Unit)
                ? NormalizeVolume(v.Amount.Value, v.Unit)
                : ((VolumeAmount?)null, (VolumeUnit?)null);
            
            volume = new ProductVolume(
                volumeId,
                productId.Value,
                v.Amount.HasValue ? VolumeAmount.From(v.Amount.Value) : null,
                v.Unit != null ? Text.From(v.Unit) : null,
                normalizedAmount,
                normalizedUnit
            );
        }

        if (model?.Meta is { } m)
            meta = new ProductMeta(
                m.Origin,
                m.Ingredients,
                m.Allergens,
                m.StorageConditionAndUse
            );

        Product product = new(
            productId.Value,
            ean != null ? Ean.From(ean) : null,
            meta,
            nutrition,
            volume
        );
        
        return product;
    }
    
    private static (VolumeAmount, VolumeUnit) NormalizeVolume(double value, string unit)
    {
        var normalizedUnit = unit.ToLowerInvariant().Trim();
        
        var (amount, unitStr) = normalizedUnit switch
        {
            "kg" => (Mass.FromKilograms(value).Grams, "g"),
            "g" => (value, "g"),
            "mg" => (Mass.FromMilligrams(value).Grams, "g"),
            
            "l" => (Volume.FromLiters(value).Milliliters, "ml"),
            "dl" => (Volume.FromDeciliters(value).Milliliters, "ml"),
            "ml" => (value, "ml"),
            
            _ => throw new InvalidOperationException($"Failed normalizing volume. Unknown unit: {unit}")
        };
        
        return (VolumeAmount.From(amount), VolumeUnit.From(unitStr));
    }
}