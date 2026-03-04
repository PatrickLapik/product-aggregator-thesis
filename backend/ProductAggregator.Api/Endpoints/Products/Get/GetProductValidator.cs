using FastEndpoints;
using FluentValidation;

namespace ProductAggregator.Api.Endpoints.Products.Get;

public class GetProductValidator : Validator<GetProductEndpointRequest>
{
    public GetProductValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Product ID is required.");
    }
}
