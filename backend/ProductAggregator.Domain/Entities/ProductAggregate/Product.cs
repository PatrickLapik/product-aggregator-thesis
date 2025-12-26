using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;
using ProductAggregator.Domain.Entities.VolumeAggregate;

namespace ProductAggregator.Domain.Entities.ProductAggregate;

public class Product : IAggregateRoot
{
    private Product() { }

    public Product(
        ProductId id,
        Ean? ean = null,
        ProductMeta? meta = null,
        ProductNutrition? nutrition = null,
        ProductVolume? volume = null
        )
    {
        Id = id;
        Ean = ean;
        Meta = meta;
        Nutrition = nutrition;
        Volume = volume;
    }

    public ProductId Id { get; private set; }
    public Ean? Ean { get; private set; }
    public ProductMeta? Meta { get; private set; }
    public ProductNutrition? Nutrition { get; private set; }
    public ProductVolume? Volume { get; private set; }
}