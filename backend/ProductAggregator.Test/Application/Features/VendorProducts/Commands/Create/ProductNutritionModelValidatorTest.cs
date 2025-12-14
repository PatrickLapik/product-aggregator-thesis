using FluentValidation.TestHelper;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using static ProductAggregator.Application.Features.VendorProducts.Commands.Create.CreateVendorProductCommandValidator;

namespace ProductAggregator.Test.Application.Features.VendorProducts.Commands.Create;

public class ProductNutritionModelValidatorShould
{
    private readonly ProductNutritionModelValidator validator;

    public ProductNutritionModelValidatorShould()
    {
        validator = new ProductNutritionModelValidator();
    }

    [Fact]
    public void PassIfEverythingIsNull()
    {
        var model = new ProductNutritionModel();
        
        var result = validator.TestValidate(model);

        result.ShouldNotHaveAnyValidationErrors();
    }
    
    [Fact]
    public void FailIfNutrientIsNegative()
    {
        var model = new ProductNutritionModel
        {
            Fat = -1
        };
        
        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.Fat);
    }
}