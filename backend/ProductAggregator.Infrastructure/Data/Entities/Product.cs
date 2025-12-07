using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("Products")]
public class ProductEF : BaseEntity
{
    public Guid Id { get; set; }
    [Required]
    public required string Ean { get; set; }
}