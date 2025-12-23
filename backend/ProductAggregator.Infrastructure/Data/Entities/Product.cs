using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("Products")]
public class ProductEF : BaseEntity
{
    public Guid Id { get; set; }
    public string? Ean { get; set; }
    public ProductVolumeEf? Volume { get; set; }
    public ProductNutritionEf? Nutrition { get; set; }
    public List<VendorProductEF> VendorProducts { get; } = [];
    public List<ProductMediaEF> Media { get; } = [];
    public List<CategoryEF> Categories { get; } = [];
    public ProductMetaEf? Meta { get; set; }
}

public class ProductMetaEf
{
    public string? Origin { get; set; }
    public string? Ingredients { get; set; }
    public string? Allergens { get; set; }
    public string? StorageConditionAndUse { get; set; }
}