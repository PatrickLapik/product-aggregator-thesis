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

    public Product UpdateMissingData(Product? incoming)
    {
        if (incoming is null)
            return this;

        Ean ??= incoming.Ean;

        if (Meta is null)
            Meta = incoming.Meta;
        else if (incoming.Meta is not null)
            Meta?.UpdateMissingData(incoming.Meta);

        if (Nutrition is null)
            Nutrition = incoming.Nutrition;
        else if (incoming.Nutrition is not null)
            Nutrition?.UpdateMissingData(incoming.Nutrition);

        return this;
    }
}
