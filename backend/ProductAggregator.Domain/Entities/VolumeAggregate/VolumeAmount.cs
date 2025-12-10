using Vogen;

[ValueObject<double>]
public partial struct VolumeAmount
{
    private static Validation Validate(double volume)
    {
        if(volume < 0) 
            return Validation.Invalid("Volume must be non-negative");
        
        if(double.IsNaN(volume))
            return Validation.Invalid("Volume must be a valid number");
        
        return Validation.Ok;
    }
}