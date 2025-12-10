namespace ProductAggregator.Domain.Entities.VolumeAggregate;

public class ProductVolume
{
    private ProductVolume() { }

    public ProductVolume(double? amount, string? unit, VolumeAmount? normalizedAmount, VolumeUnit? normalizedUnit)
    {
        Amount = amount;
        Unit = unit;
        NormalizedAmount = normalizedAmount;
        NormalizedUnit = normalizedUnit;
    }

    public double? Amount { get; private set; }
    public string? Unit { get; private set; }
    public VolumeAmount? NormalizedAmount { get; private set; }
    public VolumeUnit? NormalizedUnit { get; private set; }
}
