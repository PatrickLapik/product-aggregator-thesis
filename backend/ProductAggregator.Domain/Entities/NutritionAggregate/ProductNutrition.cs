using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Domain.Entities.NutritionAggregate;

public class ProductNutrition
{
    private ProductNutrition() { }

    public ProductNutrition(
        ProductNutritionId id,
        ProductId productId,
        NutrientAmount? fat = null,
        NutrientAmount? saturatedFat = null,
        NutrientAmount? carbohydrates = null,
        NutrientAmount? sugars = null,
        NutrientAmount? fiber = null,
        NutrientAmount? proteins = null,
        NutrientAmount? salt = null,
        NutrientAmount? sodium = null,
        NutrientAmount? alcohol = null,
        NutrientAmount? calories = null
    )
    {
        Id = id;
        ProductId = productId;
        Fat = fat;
        SaturatedFat = saturatedFat;
        Carbohydrates = carbohydrates;
        Sugars = sugars;
        Fiber = fiber;
        Proteins = proteins;
        Salt = salt;
        Sodium = sodium;
        Alcohol = alcohol;
        Calories = calories;
    }

    public ProductNutritionId Id { get; private set; }
    public ProductId ProductId { get; private set; }
    public NutrientAmount? Fat { get; private set; }
    public NutrientAmount? SaturatedFat { get; private set; }
    public NutrientAmount? Carbohydrates { get; private set; }
    public NutrientAmount? Sugars { get; private set; }
    public NutrientAmount? Fiber { get; private set; }
    public NutrientAmount? Proteins { get; private set; }
    public NutrientAmount? Salt { get; private set; }
    public NutrientAmount? Sodium { get; private set; }
    public NutrientAmount? Alcohol { get; private set; }
    public NutrientAmount? Calories { get; private set; }

    public ProductNutrition UpdateMissingData(ProductNutrition? nutrition)
    {
        Fat ??= nutrition?.Fat;
        SaturatedFat ??= nutrition?.SaturatedFat;
        Carbohydrates ??= nutrition?.Carbohydrates;
        Sugars ??= nutrition?.Sugars;
        Fiber ??= nutrition?.Fiber;
        Proteins ??= nutrition?.Proteins;
        Salt ??= nutrition?.Sodium;
        Sodium ??= nutrition?.Sodium;
        Alcohol ??= nutrition?.Alcohol;
        Calories ??= nutrition?.Calories;

        return this;
    }
}
