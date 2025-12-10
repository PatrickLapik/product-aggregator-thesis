using System.ComponentModel.DataAnnotations.Schema;
using Riok.Mapperly.Abstractions;

namespace ProductAggregator.Infrastructure.Data.Entities;
 

[Table("ProductNutritions")]
public class ProductNutritionEf
{
    [MapperIgnore]
    public Guid Id { get; set; }
    [MapperIgnore]
    public Guid ProductId { get; set; }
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
    [MapperIgnore]
    public ProductEF Product { get; set; } = null!;
}