using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Domain.Entities.VolumeAggregate;

public class ProductVolume
{
    private ProductVolume() { }

    public ProductVolume(ProductId productId, double? amount, string? unit, VolumeAmount? normalizedAmount, VolumeUnit? normalizedUnit)
    {
        ProductId = productId;
        Amount = amount;
        Unit = unit;
        NormalizedAmount = normalizedAmount;
        NormalizedUnit = normalizedUnit;
    }

    public ProductId ProductId { get; private set; }
    public double? Amount { get; private set; }
    public string? Unit { get; private set; }
    public VolumeAmount? NormalizedAmount { get; private set; }
    public VolumeUnit? NormalizedUnit { get; private set; }
}
