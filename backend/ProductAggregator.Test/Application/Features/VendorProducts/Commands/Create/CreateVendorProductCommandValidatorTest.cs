using ProductAggregator.Application.Features.VendorProducts.Commands.Create;

namespace ProductAggregator.Test.Application.Features.VendorProducts.Commands.Create;

public class CreateVendorProductCommandValidatorShould
{
    private readonly CreateVendorProductCommandValidator validator;

    public CreateVendorProductCommandValidatorShould()
    {
        validator = new CreateVendorProductCommandValidator();
    }

    // [Fact]
    // public void ShouldFail
}
