using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("Products")]
public class ProductEF : BaseEntity
{
    public Guid Id { get; set; }
    public string? Ean { get; set; }
    [Column(TypeName = "jsonb")]
    public ProductMetaEf? Meta { get; set; }
}

public class ProductMetaEf
{
    public string? Origin { get; set; }
    public string? Ingredients { get; set; }
    public string? Allergens { get; set; }
    public string? StorageConditionAndUse { get; set; }
    public ProductNutritionEf? Nutrition { get; set; }
    public ProductVolumeEf? Volume { get; set; }
}

public class ProductVolumeEf
{
    public double? Volume { get; set; }
    public string? Unit { get; set; }
}

public class ProductNutritionEf
{
    public double? Fat { get; set; }
    public double? SaturatedFat { get; set; }
    public double? Carbohydrates { get; set; }
    public double? Sugars { get; set; }
    public double? Fiber { get; set; }
    public double? Proteins { get; set; }
    public double? Salt { get; set; }
    public double? Sodium { get; set; }
    public double? Alcohol { get; set; }
    public double? Calories { get; set; }
}