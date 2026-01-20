using FastEndpoints;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;

namespace ProductAggregator.Api.Endpoints.VendorProducts.Create;

public class CreateVendorProductMapper
    : RequestMapper<CreateVendorProductRequest, CreateVendorProductCommand>
{
    public CreateVendorProductCommand ToCommand(CreateVendorProductRequest r) =>
        new(
            r.VendorId,
            new VendorProductModel
            {
                Url = r.Url,
                Sku = r.Sku,
                Title = r.Title,
                Description = r.Description,
                Product = new ProductModel
                {
                    Ean = r.Ean,
                    Media = MapMedia(r),
                    Volume = MapVolume(r),
                    Nutrition = MapNutrition(r),
                    Meta = MapMeta(r),
                },
                Price = new PriceModel
                {
                    Amount = r.PriceBaseAmount,
                    PriceMulitplier = r.PriceMultiplier,
                    PriceType = r.PriceType,
                },
            }
        );

    private static ProductMediaModel? MapMedia(CreateVendorProductRequest r) =>
        r.MediaUrl is not null ? new ProductMediaModel { Url = r.MediaUrl } : null;

    private static ProductVolumeModel? MapVolume(CreateVendorProductRequest r) =>
        r.VolumeAmount is not null || r.VolumeUnit is not null
            ? new ProductVolumeModel { Amount = r.VolumeAmount, Unit = r.VolumeUnit }
            : null;

    private static ProductNutritionModel? MapNutrition(CreateVendorProductRequest r) =>
        r.NutritionFat is not null
        || r.NutritionSaturatedFat is not null
        || r.NutritionCarbohydrates is not null
        || r.NutritionSugars is not null
        || r.NutritionFiber is not null
        || r.NutritionProteins is not null
        || r.NutritionSalt is not null
        || r.NutritionSodium is not null
        || r.NutritionAlcohol is not null
        || r.NutritionCalories is not null
            ? new ProductNutritionModel
            {
                Fat = r.NutritionFat,
                SaturatedFat = r.NutritionSaturatedFat,
                Carbohydrates = r.NutritionCarbohydrates,
                Sugars = r.NutritionSugars,
                Fiber = r.NutritionFiber,
                Proteins = r.NutritionProteins,
                Salt = r.NutritionSalt,
                Sodium = r.NutritionSodium,
                Alcohol = r.NutritionAlcohol,
                Calories = r.NutritionCalories,
            }
            : null;

    private static ProductMetaModel? MapMeta(CreateVendorProductRequest r) =>
        r.MetaOrigin is not null
        || r.MetaIngredients is not null
        || r.MetaAllergens is not null
        || r.MetaStorageConditionAndUse is not null
            ? new ProductMetaModel
            {
                Origin = r.MetaOrigin,
                Ingredients = r.MetaIngredients,
                Allergens = r.MetaAllergens,
                StorageConditionAndUse = r.MetaStorageConditionAndUse,
            }
            : null;
}
