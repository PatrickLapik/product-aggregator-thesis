using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.NutritionAggregate;

namespace ProductAggregator.Domain.Entities.ProductAggregate;

public class Product : AggregateRoot
{
    private Product() { }

    public Product(
        ProductId id,
        Ean? ean = null,
        ProductMeta? meta = null,
        ProductNutrition? nutrition = null
    )
    {
        Id = id;
        Ean = ean;
        Meta = meta;
        Nutrition = nutrition;
    }

    public ProductId Id { get; private set; }
    public Ean? Ean { get; private set; }
    public ProductMeta? Meta { get; private set; }
    public ProductNutrition? Nutrition { get; private set; }
}
