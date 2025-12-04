using System.ComponentModel.DataAnnotations;

namespace ProductAggregator.Infrastructure.Data.Models;

public class VendorEF : BaseModel
{
    public Guid Id { get; set; } 

    [Required]
    public required string Name { get; set; }

    [Required]
    public required string WebsiteUrl { get; set; }
}