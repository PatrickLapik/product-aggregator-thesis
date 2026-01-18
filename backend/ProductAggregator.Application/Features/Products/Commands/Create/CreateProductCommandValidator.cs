using FluentValidation;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.Features.Products.Commands.Create;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        When(
            x => !string.IsNullOrWhiteSpace(x.Ean),
            () =>
            {
                RuleFor(x => x.Ean)
                    .Must(BeOnlyDigits)
                    .WithMessage("EAN must contain only digits")
                    .Length(13)
                    .WithMessage("EAN must be 13 digits long")
                    .Must(HaveValidChecksum)
                    .WithMessage("EAN must have a valid checksum");
            }
        );
    }

    private static bool BeOnlyDigits(string? ean)
    {
        return !string.IsNullOrWhiteSpace(ean) && ean.All(char.IsDigit);
    }

    private static bool HaveValidChecksum(string? ean)
    {
        if (string.IsNullOrWhiteSpace(ean) || ean.Length != 13)
            return false;

        return Ean.IsValidChecksum(ean);
    }
}
