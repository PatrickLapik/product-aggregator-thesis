using FastEndpoints;
using FluentValidation;
using ProductAggregator.Application.Common.Enums;

namespace ProductAggregator.Api.Endpoints.Products.GetAll;

public class GetAllProductsValidator : Validator<GetAllProductsRequest>
{
    public GetAllProductsValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0).WithMessage("Page must be greater than 0.");
        RuleFor(x => x.Limit).GreaterThan(0).WithMessage("Limit must be greater than 0.");
        RuleFor(x => x.Order)
            .IsInEnum()
            .When(x => x.Order.HasValue)
            .WithMessage("Invalid sort order.");
        RuleFor(x => x.Field)
            .IsInEnum()
            .When(x => x.Field.HasValue)
            .WithMessage("Invalid sortable field.");
    }
}
