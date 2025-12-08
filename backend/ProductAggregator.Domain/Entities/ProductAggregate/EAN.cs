using Vogen;

namespace ProductAggregator.Domain.Entities.ProductAggregate;
 
[ValueObject<string>]
public readonly partial struct Ean
{
    private static Validation Validate(string ean)
    {
        if (string.IsNullOrWhiteSpace(ean))
            return Validation.Invalid("EAN cannot be emtpy"); 
        
        if (!ean.All(char.IsDigit))
            return Validation.Invalid("EAN must contain only digits");
        
        if (ean.Length != 13)
            return Validation.Invalid("EAN must be 13 digits long");
        
        if (!IsValidChecksum(ean))
            return Validation.Invalid("EAN must have a valid checksum");
        
        return Validation.Ok;
    }
    private static string NormalizeInput(string ean) => ean.Trim();
    private static bool IsValidChecksum(string ean)
    {
        var sum = 0;
        
        for(var i = 0; i < ean.Length - 1; i++)
        {
            int digit  = ean[i] - '0';
            
            sum += (i % 2 == 0) ? digit : digit * 3;
        }
        
        var checksum = (10 - (sum % 10)) % 10;
        var lastDigit = ean[^1] - '0';
        
        return lastDigit == checksum;
    }
}