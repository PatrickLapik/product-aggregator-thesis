namespace ProductAggregator.Domain.Entities.ProductAggregate;

public class ProductMeta
{
    private ProductMeta() { }

    public ProductMeta(
        string? origin = null,
        string? ingredients = null,
        string? allergens = null,
        string? storageConditionAndUse = null,
        string? category = null
    )
    {
        Origin = origin;
        Ingredients = ingredients;
        Allergens = allergens;
        StorageConditionAndUse = storageConditionAndUse;
        Category = category;
    }

    public string? Origin { get; private set; }
    public string? Ingredients { get; private set; }
    public string? Allergens { get; private set; }
    public string? StorageConditionAndUse { get; private set; }
    public string? Category { get; private set; }

    public ProductMeta UpdateMissingData(ProductMeta? meta)
    {
        Origin ??= meta?.Origin;
        Ingredients ??= meta?.Ingredients;
        Allergens ??= meta?.Allergens;
        StorageConditionAndUse ??= meta?.StorageConditionAndUse;
        Category ??= meta?.Category;

        return this;
    }
}
