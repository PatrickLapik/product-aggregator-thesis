using FastEndpoints;
using FluentValidation;

namespace ProductAggregator.Api.Endpoints.ShoppingCart.Post;

public class AddItemValidator : Validator<AddItemRequest>
{
    public AddItemValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty().WithMessage("Product ID is required.");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than 0.");
    }
}
