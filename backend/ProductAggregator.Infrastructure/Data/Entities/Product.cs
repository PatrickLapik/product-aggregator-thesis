using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("Products")]
public class ProductEF : BaseEntity
{
    public Guid Id { get; set; }
    public required string Ean { get; set; }
}