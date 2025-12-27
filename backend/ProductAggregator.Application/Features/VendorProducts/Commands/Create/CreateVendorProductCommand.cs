using MediatR;
using ProductAggregator.Domain.Entities.PriceAggregate;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create;

public record CreateVendorProductCommand(
    Guid VendorId,
    CreateVendorProductModel VendorProduct
) : IRequest;

public sealed class CreateVendorProductModel
{
    public string Url { get; init; } = null!;
    public string Sku { get; init; } = null!;
    public string? Title { get; init; }
    public string? Description { get; init; }
    public ProductModel? Product { get; init; }
    public PriceModel Price { get; init; } = null!;
}

public sealed class ProductModel
{
    public string? Ean { get; init; }
    public List<ProductMediaModel>? Media { get; init; }
    public ProductVolumeModel? Volume { get; init; }
    public ProductNutritionModel? Nutrition { get; init; }
    public ProductMetaModel? Meta { get; init; }
}

public sealed class PriceModel
{
    public decimal Amount { get; init; }
    public decimal PriceMulitplier { get; init; }
    public PriceType Type { get; init; }
}

public sealed class ProductVolumeModel
{
    public double? Amount { get; init; }
    public string? Unit { get; init; }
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
}

public sealed class ProductMediaModel
{
    public string Url { get; init; } = null!;
}