using FastEndpoints;
using FluentValidation;

namespace ProductAggregator.Api.Endpoints.ShoppingCartItem.Put;

public class UpdateItemValidator : Validator<UpdateItemRequest>
{
    public UpdateItemValidator()
    {
        RuleFor(x => x.ItemId).NotEmpty().WithMessage("Shopping Cart Item ID is required.");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than 0.");
    }
}
