using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Domain.Entities.NutritionAggregate;

public class ProductNutrition
{
    private ProductNutrition() { }

    public ProductNutrition(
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
}
