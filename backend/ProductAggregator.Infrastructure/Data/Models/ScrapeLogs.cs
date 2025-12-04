using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAggregator.Infrastructure.Data.Models;

[Table("ScrapeLog")]
public class ScrapeLog : BaseModel
{
    public Guid Id { get; set; }

    [Required]
    public required string RequestUrl { get; set; }

    public string? RequestBody { get; set; }

    public string? ResponseBody { get; set; }
}