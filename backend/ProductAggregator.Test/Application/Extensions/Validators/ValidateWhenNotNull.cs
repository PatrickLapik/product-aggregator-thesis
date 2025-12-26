using FluentValidation;
using FluentValidation.TestHelper;
using ProductAggregator.Application.Extensions.Validators;

namespace ProductAggregator.Test.Application.Extensions.Validators;

public class ValidateWhenNotNullShould
{
    private readonly TestModelValidator _validator = new();

    [Fact]
    public void ErrorWhenProvidedValueIsEmptyString()
    {
        var model = new TestModel
        {
            Value = " "
        };
        
        var result = _validator.TestValidate(model);
        
        result.ShouldHaveValidationErrorFor(x => x.Value);
    }
    
    [Fact]
    public void NotErrorWhenValueIsNull()
    {
        var model = new TestModel
        {
            Value = null
        };
        
        var result = _validator.TestValidate(model);
        
        result.ShouldNotHaveValidationErrorFor(x => x.Value);
    }
    
    [Fact]
    public void NotErrorWhenValidString()
    {
        var model = new TestModel
        {
            Value = "Valid String"
        };
        
        var result = _validator.TestValidate(model);
        
        result.ShouldNotHaveValidationErrorFor(x => x.Value);
    } 
}

public sealed class TestModel
{
    public string? Value { get; set; }
}

public sealed class TestModelValidator : AbstractValidator<TestModel>
{
    public TestModelValidator()
    {
        RuleFor(x => x.Value)
            .NotEmpty()
            .WithMessage("Not null mister")
            .MinimumLength(5)
            .WithMessage("Should not be shorter than 5 characters")
            .ValidateWhenNotNull();
    }
}


