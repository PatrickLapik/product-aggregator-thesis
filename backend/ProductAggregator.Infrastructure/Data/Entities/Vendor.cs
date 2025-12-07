using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("Vendors")]
public class VendorEF : BaseEntity
{
    public Guid Id { get; set; } 

    [Required]
    public required string Name { get; set; }

    [Required]
    public required string WebsiteUrl { get; set; }
}