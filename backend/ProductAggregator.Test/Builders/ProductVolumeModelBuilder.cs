using ProductAggregator.Application.Features.VendorProducts.Commands.Create;

namespace ProductAggregator.Test.Builders;

public class ProductVolumeModelBuilder
{
    double? Amount = 100;
    string? Unit = "ml";
    
    public ProductVolumeModelBuilder WithAmount(double? amount)
    {
        Amount = amount;
        return this;
    }
    
    public ProductVolumeModelBuilder WithUnit(string? unit)
    {
        Unit = unit;
        return this;
    }
    
    public ProductVolumeModel Build()
    {
        return new ProductVolumeModel
        {
            Amount = Amount,
            Unit = Unit
        };
    }
}