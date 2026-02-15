using System.Text.Json;
using ProductAggregator.Application.Events.VendorProducts;
using ProductAggregator.Application.Events.VendorProducts.VendorProductRecieved;
using ProductAggregator.Infrastructure.BackgroundServices;

namespace ProductAggregator.Infrastructure.Extensions;

public static class VendorProductRecievedExtension
{
    public static VendorProductRecievedEvent ToVendorProductRecievedEvent(
        this VendorProductRecieved received,
        Guid vendorId
    )
    {
        var vendorProductModel = new VendorProductModel
        {
            Url = received.Url,
            Sku = received.Sku,
            Title = received.Title,
            Description = received.Description,
            Product = new ProductModel
            {
                Ean = received.Ean,
                Media = received.MediaUrl is not null
                    ? new ProductMediaModel { Url = received.MediaUrl }
                    : null,
                UnitAmount = new ProductUnitAmountModel
                {
                    Amount = received.VolumeAmount is not null ? received.VolumeAmount : null,
                    MeasurementUnit = received.VolumeUnit ?? string.Empty,
                },
                Nutrition = HasNutritionData(received)
                    ? new ProductNutritionModel
                    {
                        Fat = received.NutritionFat,
                        SaturatedFat = received.NutritionSaturatedFat,
                        Carbohydrates = received.NutritionCarbohydrates,
                        Sugars = received.NutritionSugars,
                        Fiber = received.NutritionFiber,
                        Proteins = received.NutritionProteins,
                        Salt = received.NutritionSalt,
                        Sodium = received.NutritionSodium,
                        Alcohol = received.NutritionAlcohol,
                        Calories = received.NutritionCalories,
                    }
                    : null,
                Meta = HasMetaData(received)
                    ? new ProductMetaModel
                    {
                        Origin = received.MetaOrigin,
                        Ingredients = received.MetaIngredients,
                        Allergens = received.MetaAllergens,
                        StorageConditionAndUse = received.MetaStorageConditionAndUse,
                        Category = received.MetaCategory,
                    }
                    : null,
            },
            Price = new PriceModel
            {
                Amount = Math.Round(received.PriceBaseAmount, 2),
                UnitPrice = Math.Round(received.UnitPrice, 2),
                FinalAmount = Math.Round(received.PriceFinalAmount, 2),
                PriceType = received.PriceType,
            },
        };

        return new VendorProductRecievedEvent(vendorId, vendorProductModel);
    }

    private static bool HasNutritionData(VendorProductRecieved received) =>
        received.NutritionFat.HasValue
        || received.NutritionSaturatedFat.HasValue
        || received.NutritionCarbohydrates.HasValue
        || received.NutritionSugars.HasValue
        || received.NutritionFiber.HasValue
        || received.NutritionProteins.HasValue
        || received.NutritionSalt.HasValue
        || received.NutritionSodium.HasValue
        || received.NutritionAlcohol.HasValue
        || received.NutritionCalories.HasValue;

    private static bool HasMetaData(VendorProductRecieved received) =>
        received.MetaOrigin is not null
        || received.MetaIngredients is not null
        || received.MetaAllergens is not null
        || received.MetaStorageConditionAndUse is not null
        || received.MetaCategory is not null;
}
