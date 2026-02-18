using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Test.Builders;

public class ProductMetaBuilder
{
    private string? _origin = "Eesti";
    private string? _ingredients = "Kama, kiluvõileib";
    private string? _allergens = "Kohutav hais";
    private string? _storage = "Mitte taguotsas";
    private string? _category = "bruh -> burh";

    public ProductMetaBuilder WithOrigin(string? origin)
    {
        _origin = origin;
        return this;
    }

    public ProductMetaBuilder WithIngredients(string? ingredients)
    {
        _ingredients = ingredients;
        return this;
    }

    public ProductMetaBuilder WithAllergens(string? allergens)
    {
        _allergens = allergens;
        return this;
    }

    public ProductMetaBuilder WithStorage(string? storage)
    {
        _storage = storage;
        return this;
    }

    public ProductMetaBuilder WithCategory(string? category)
    {
        _category = category;
        return this;
    }

    public static ProductMetaBuilder Empty()
    {
        return new ProductMetaBuilder()
            .WithOrigin(null)
            .WithIngredients(null)
            .WithAllergens(null)
            .WithStorage(null)
            .WithCategory(null);
    }

    public ProductMeta Build()
    {
        return new ProductMeta(_origin, _ingredients, _allergens, _storage, _category);
    }
}
