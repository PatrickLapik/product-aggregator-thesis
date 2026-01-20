using ProductAggregator.Domain.Entities.PriceAggregate;

namespace ProductAggregator.Api.Endpoints.VendorProducts.Create;

public class CreateVendorProductRequest
{
    public Guid VendorId { get; init; }

    // Vendor Product
    public string Url { get; init; } = null!;
    public string Sku { get; init; } = null!;
    public string? Title { get; init; }
    public string? Description { get; init; }

    // Product
    public string? Ean { get; init; }

    // Product Media
    public string? MediaUrl { get; init; }

    // Product Volume
    public double? VolumeAmount { get; init; }
    public string? VolumeUnit { get; init; }

    // Product Nutrition
    public double? NutritionFat { get; init; }
    public double? NutritionSaturatedFat { get; init; }
    public double? NutritionCarbohydrates { get; init; }
    public double? NutritionSugars { get; init; }
    public double? NutritionFiber { get; init; }
    public double? NutritionProteins { get; init; }
    public double? NutritionSalt { get; init; }
    public double? NutritionSodium { get; init; }
    public double? NutritionAlcohol { get; init; }
    public double? NutritionCalories { get; init; }

    // Product Meta
    public string? MetaOrigin { get; init; }
    public string? MetaIngredients { get; init; }
    public string? MetaAllergens { get; init; }
    public string? MetaStorageConditionAndUse { get; init; }

    // Price
    public decimal PriceBaseAmount { get; init; }
    public decimal PriceMultiplier { get; init; }
    public PriceType PriceType { get; init; }
}
