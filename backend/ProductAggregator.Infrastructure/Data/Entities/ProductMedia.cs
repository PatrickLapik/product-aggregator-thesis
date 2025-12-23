using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("ProductMedia")]
public class ProductMediaEF : BaseEntity
{
    public Guid ProductId { get; set; }
    public ProductEF Product { get; set; } = null!;
    public Guid MediaId { get; set; }
    public MediaEF Media { get; set; } = null!;
}