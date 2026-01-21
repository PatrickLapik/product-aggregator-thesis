using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.UnitAmountAggregate;

namespace ProductAggregator.Domain.Entities.ProductAggregate;

public class Product : AggregateRoot
{
    private Product() { }

    public Product(
        ProductId id,
        Ean? ean = null,
        ProductMeta? meta = null,
        ProductNutrition? nutrition = null,
        UnitAmount? unitAmount = null
    )
    {
        Id = id;
        Ean = ean;
        Meta = meta;
        Nutrition = nutrition;
        UnitAmount = unitAmount;
    }

    public ProductId Id { get; private set; }
    public Ean? Ean { get; private set; }
    public ProductMeta? Meta { get; private set; }
    public ProductNutrition? Nutrition { get; private set; }
    public UnitAmount? UnitAmount { get; private set; }
}
