using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAggregator.Infrastructure.Data.Models;

[Table("Vendors")]
public class VendorEF : BaseModel
{
    public Guid Id { get; set; } 

    [Required]
    public required string Name { get; set; }

    [Required]
    public required string WebsiteUrl { get; set; }
}