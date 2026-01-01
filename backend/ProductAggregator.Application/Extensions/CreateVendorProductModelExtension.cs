using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VolumeAggregate;

namespace ProductAggregator.Application.Extensions;

public static class CreateVendorProductModelExtension
{
    public static string ToEmbeddingFormat(this CreateVendorProductModel model)
    {
        if (model == null) return String.Empty;
        
        var (amount, unit, origin) = (
            model.Product?.Volume?.Amount,
            model.Product?.Volume?.Unit,
            model.Product?.Meta?.Origin
          );
        
        return 
            $"Product: {model.Title}" +
            amount != null && unit != null ? $"Volume: {amount} {unit}" : String.Empty +
            origin != null ? $"Origin: {origin}" : String.Empty +
            $"Description: {model.Description}"
        ;
    }
    
    public static Product ToProductAggregate(this CreateVendorProductModel model)
    {
        var productId = ProductId.From(Guid.NewGuid());
        var ean = model.Product?.Ean;
        ProductNutrition? nutrition = null;
        ProductVolume? volume = null;
        ProductMeta? meta = null;

        if (model.Product?.Nutrition is { } n)
        {
            var nutritionId = ProductNutritionId.From(Guid.NewGuid());
            nutrition = new ProductNutrition(
                nutritionId,
                productId,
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

        if (model.Product?.Volume is { } v)
        {
            var volumeId = ProductVolumeId.From(Guid.NewGuid());
            volume = new ProductVolume(
                volumeId,
                productId,
                v.Amount,
                v.Unit,
                null,
                null
            );
        }

        if (model.Product?.Meta is { } m)
            meta = new ProductMeta(
                m.Origin,
                m.Ingredients,
                m.Allergens,
                m.StorageConditionAndUse
            );

        Product product = new(
            productId,
            ean != null ? Ean.From(ean) : null,
            meta,
            nutrition,
            volume
        );
        
        return product;
    }
}