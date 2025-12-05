using Vogen;

namespace ProductAggregator.Domain.VendorAggregate;

[ValueObject<string>]
public readonly partial struct VendorName
{
    private static Validation Validate(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Validation.Invalid("Vendor name cannot be empty or a whitespace");
        
        return Validation.Ok;
    }
    
    private static string NormalizeInput(string name) => name.Trim();
}