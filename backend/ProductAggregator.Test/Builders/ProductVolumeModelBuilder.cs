using ProductAggregator.Application.Features.VendorProducts.Commands.Create;

namespace ProductAggregator.Test.Builders;

public class ProductVolumeModelBuilder
{
    decimal? Amount = 100;
    string? Unit = "ml";

    public ProductVolumeModelBuilder WithAmount(decimal? amount)
    {
        Amount = amount;
        return this;
    }

    public ProductVolumeModelBuilder WithUnit(string? unit)
    {
        Unit = unit;
        return this;
    }

    public ProductUnitAmountModel Build()
    {
        return new ProductUnitAmountModel { Amount = Amount, MeasurementUnit = Unit ?? "" };
    }
}
