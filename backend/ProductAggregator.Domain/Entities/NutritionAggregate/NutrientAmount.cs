using Vogen;

[ValueObject<double>]
public partial struct NutrientAmount
{
    private static Validation Validate(double amount)
    {
        if(amount < 0) 
            return Validation.Invalid("Nutrient amount must be non-negative");
        
        if(double.IsNaN(amount))
            return Validation.Invalid("Nutrient amount must be a valid number");
        
        return Validation.Ok;
    }
}