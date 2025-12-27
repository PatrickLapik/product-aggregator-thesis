using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("Vendors")]
public class VendorEF : BaseEntity
{
    public Guid Id { get; set; } 
    public required string Name { get; set; }
    public required string WebsiteUrl { get; set; }
    public List<VendorProductEF> VendorProducts { get; } = [];
}