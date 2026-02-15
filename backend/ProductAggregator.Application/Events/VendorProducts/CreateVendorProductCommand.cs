using System.Text.Json.Serialization;
using ProductAggregator.Domain.Entities.PriceAggregate;

namespace ProductAggregator.Application.Events.VendorProducts;

public sealed class VendorProductModel
{
    public string Url { get; init; } = null!;
    public string Sku { get; init; } = null!;
    public string? Title { get; init; }
    public string? Description { get; init; }
    public ProductModel Product { get; init; } = null!;
    public PriceModel Price { get; init; } = null!;
}

public sealed class ProductModel
{
    public string? Ean { get; init; }
    public ProductMediaModel? Media { get; init; }
    public ProductNutritionModel? Nutrition { get; init; }
    public ProductMetaModel? Meta { get; init; }
    public ProductUnitAmountModel UnitAmount { get; init; } = null!;
}

public sealed class PriceModel
{
    public decimal Amount { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal FinalAmount { get; init; }
    public PriceType PriceType { get; init; }
}

public sealed class ProductUnitAmountModel
{
    public decimal? Amount { get; init; }
    public string MeasurementUnit { get; init; } = null!;
}

public sealed class ProductNutritionModel
{
    public double? Fat { get; init; }
    public double? SaturatedFat { get; init; }
    public double? Carbohydrates { get; init; }
    public double? Sugars { get; init; }
    public double? Fiber { get; init; }
    public double? Proteins { get; init; }
    public double? Salt { get; init; }
    public double? Sodium { get; init; }
    public double? Alcohol { get; init; }
    public double? Calories { get; init; }
}

public sealed class ProductMetaModel
{
    public string? Origin { get; init; }
    public string? Ingredients { get; init; }
    public string? Allergens { get; init; }
    public string? StorageConditionAndUse { get; init; }
    public string? Category { get; init; }
}

public sealed class ProductMediaModel
{
    public string Url { get; init; } = null!;
}
