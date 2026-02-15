using System.Text.Json;
using System.Text.Json.Serialization;
using ProductAggregator.Domain.Entities.PriceAggregate;

namespace ProductAggregator.Infrastructure.BackgroundServices;

public record VendorProductRecieved(
    string Url,
    string Sku,
    string? Title,
    string? Description,
    string? Ean,
    string? MediaUrl,
    decimal? VolumeAmount,
    string? VolumeUnit,
    double? NutritionFat,
    double? NutritionSaturatedFat,
    double? NutritionCarbohydrates,
    double? NutritionSugars,
    double? NutritionFiber,
    double? NutritionProteins,
    double? NutritionSalt,
    double? NutritionSodium,
    double? NutritionAlcohol,
    double? NutritionCalories,
    string? MetaOrigin,
    string? MetaIngredients,
    string? MetaAllergens,
    string? MetaStorageConditionAndUse,
    decimal PriceBaseAmount,
    decimal PriceFinalAmount,
    string? MetaCategory,
    [property: JsonConverter(typeof(JsonStringEnumConverter))] PriceType PriceType,
    decimal UnitPrice
);
