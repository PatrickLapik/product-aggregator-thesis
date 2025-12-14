using FluentValidation.TestHelper;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using static ProductAggregator.Application.Features.VendorProducts.Commands.Create.CreateVendorProductCommandValidator;

namespace ProductAggregator.Test.Application.Features.VendorProducts.Commands.Create;

public class CreateVendorProductModelValidatorShould
{
    private readonly CreateVendorProductModelValidator validator;

    public CreateVendorProductModelValidatorShould()
    {
        validator = new CreateVendorProductModelValidator();
    }

    [Fact]
    public void PassIfProductIsNull()
    {
        var model = new CreateVendorProductModel
        {
            Url = "http://example.com/product",
            Product = null
        };

        var result = validator.TestValidate(model);

        result.ShouldNotHaveValidationErrorFor(x => x.Product);
    }

    [Fact]
    public void FailIfProductEanIsInvalid()
    {
        var model = new CreateVendorProductModel
        {
            Url = "http://example.com/product",
            Product = new ProductModel
            {
                Ean = "1234567890123"
            }
        };

        var result = validator.TestValidate(model);

        result.ShouldHaveValidationErrorFor(x => x.Product!.Ean);
    }
}