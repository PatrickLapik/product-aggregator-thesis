using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Test.Builders;

public class ProductNutritionBuilder
{
    private ProductNutritionId _id = ProductNutritionId.From(Guid.NewGuid());
    private ProductId _productId = ProductId.From(Guid.NewGuid());
    private NutrientAmount? _fat = NutrientAmount.From(10.5);
    private NutrientAmount? _saturatedFat = NutrientAmount.From(2.0);
    private NutrientAmount? _carbohydrates = NutrientAmount.From(20);
    private NutrientAmount? _sugars = NutrientAmount.From(5);
    private NutrientAmount? _fiber = NutrientAmount.From(3);
    private NutrientAmount? _proteins = NutrientAmount.From(15);
    private NutrientAmount? _salt = NutrientAmount.From(0.5);
    private NutrientAmount? _sodium = NutrientAmount.From(0.2);
    private NutrientAmount? _alcohol = NutrientAmount.From(0.0);
    private NutrientAmount? _calories = NutrientAmount.From(250);

    public ProductNutritionBuilder WithIds(Guid id, Guid productId)
    {
        _id = ProductNutritionId.From(id);
        _productId = ProductId.From(productId);
        return this;
    }

    public ProductNutritionBuilder WithFat(double? val)
    {
        _fat = val.HasValue ? NutrientAmount.From(val.Value) : null;
        return this;
    }

    public ProductNutritionBuilder WithSaturatedFat(double? val)
    {
        _saturatedFat = val.HasValue ? NutrientAmount.From(val.Value) : null;
        return this;
    }

    public ProductNutritionBuilder WithCarbs(double? val)
    {
        _carbohydrates = val.HasValue ? NutrientAmount.From(val.Value) : null;
        return this;
    }

    public ProductNutritionBuilder WithSugars(double? val)
    {
        _sugars = val.HasValue ? NutrientAmount.From(val.Value) : null;
        return this;
    }

    public ProductNutritionBuilder WithProteins(double? val)
    {
        _proteins = val.HasValue ? NutrientAmount.From(val.Value) : null;
        return this;
    }

    public ProductNutritionBuilder WithCalories(double? val)
    {
        _calories = val.HasValue ? NutrientAmount.From(val.Value) : null;
        return this;
    }

    // Static helper to create a completely empty nutrition profile for testing updates
    public static ProductNutritionBuilder Empty()
    {
        var builder = new ProductNutritionBuilder
        {
            _fat = null,
            _saturatedFat = null,
            _carbohydrates = null,
            _sugars = null,
            _fiber = null,
            _proteins = null,
            _salt = null,
            _sodium = null,
            _alcohol = null,
            _calories = null,
        };
        return builder;
    }

    public ProductNutrition Build()
    {
        return new ProductNutrition(
            _id,
            _productId,
            _fat,
            _saturatedFat,
            _carbohydrates,
            _sugars,
            _fiber,
            _proteins,
            _salt,
            _sodium,
            _alcohol,
            _calories
        );
    }
}
