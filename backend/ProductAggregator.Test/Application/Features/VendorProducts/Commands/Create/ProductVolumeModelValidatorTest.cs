using FluentValidation.TestHelper;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Test.Builders;
using static ProductAggregator.Application.Features.VendorProducts.Commands.Create.CreateVendorProductCommandValidator;

namespace ProductAggregator.Test.Application.Features.VendorProducts.Commands.Create;

public class ProductVolumeModelValidatorShould
{
    private readonly ProductVolumeModelValidator validator;
    private readonly ProductVolumeModelBuilder builder;

    public ProductVolumeModelValidatorShould()
    {
        validator = new ProductVolumeModelValidator();
        builder = new ProductVolumeModelBuilder();
    }

    [Fact]
    public void PassIfAmountAndUnitIsProvided()
    {
        var model = builder
            .Build();

        var result = validator.TestValidate(model);

        result.ShouldNotHaveValidationErrorFor(x => x.Amount);
        result.ShouldNotHaveValidationErrorFor(x => x.Unit);
    }

    [Fact]
    public void FailIfAmountIsGivenButUnitIsMissing()
    {
        var model = builder
            .WithUnit(null)
            .Build();

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.Unit);
    }
    
    [Fact]
    public void FailIfUnitIsGivenButAmountIsMissing()
    {
        var model = builder
            .WithAmount(null)
            .Build();

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.Amount);
    }
    
    [Fact]
    public void FailIfAmountIsNegative()
    {
        var model = builder
            .WithAmount(-10)
            .Build();

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.Amount);
    }   
    
    [Fact]
    public void FailIfUnitIsEmptyString()
    {
        var model = builder
            .WithUnit("  ")
            .Build();

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.Amount);
    }
    
    [Fact]
    public void PassIfBothAmountAndUnitAreMissing()
    {
        var model = builder
            .WithAmount(null)
            .WithUnit(null)
            .Build();

        var result = validator.TestValidate(model);

        result.ShouldNotHaveValidationErrorFor(x => x.Amount);
        result.ShouldNotHaveValidationErrorFor(x => x.Unit);
    }
}