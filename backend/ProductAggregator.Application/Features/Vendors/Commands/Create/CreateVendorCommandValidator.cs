using FluentValidation;

namespace ProductAggregator.Application.Features.Vendors.Commands.Create;

public class CreateVendorCommandValidator : AbstractValidator<CreateVendorCommand>
{
    public CreateVendorCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Vendor name must not be empty.");

        RuleFor(x => x.WebsiteUrl)
            .NotEmpty().WithMessage("Website URL must not be empty.")
            .Must(uri => Uri.IsWellFormedUriString(uri, UriKind.Absolute))
            .WithMessage("Website URL must be a valid absolute URL.");
    }
}