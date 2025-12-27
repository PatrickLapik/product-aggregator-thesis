using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("Prices")]
public class PriceEF : BaseEntity
{
    public Guid Id { get; set; }
    public Guid VendorId { get; set; }
    public Guid ProductId { get; set; }
    public decimal Amount { get; set; }
    public decimal PriceMultiplier { get; set; } = 1.0m;
    public PriceType Type { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public VendorProductEF VendorProduct { get; set; } = null!;
}

public enum PriceType
{
    Regular, 
    Member,
    Campaign
}