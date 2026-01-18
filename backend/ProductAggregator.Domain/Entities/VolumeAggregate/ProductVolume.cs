using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Domain.Entities.VolumeAggregate;

public class ProductVolume
{
    private ProductVolume() { }

    public ProductVolume(
        ProductVolumeId id,
        ProductId productId,
        VolumeAmount? amount,
        Text? unit,
        VolumeAmount? normalizedAmount = null,
        VolumeUnit? normalizedUnit = null
    )
    {
        Id = id;
        ProductId = productId;
        Amount = amount;
        Unit = unit;
        NormalizedAmount = normalizedAmount;
        NormalizedUnit = normalizedUnit;
    }

    public ProductVolumeId Id { get; private set; }
    public ProductId ProductId { get; private set; }
    public VolumeAmount? Amount { get; private set; }
    public Text? Unit { get; private set; }
    public VolumeAmount? NormalizedAmount { get; private set; }
    public VolumeUnit? NormalizedUnit { get; private set; }
}
