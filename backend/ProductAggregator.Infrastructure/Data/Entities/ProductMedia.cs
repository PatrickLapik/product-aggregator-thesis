using System.ComponentModel.DataAnnotations.Schema;
using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("ProductMedia")]
public class ProductMediaEF
{
    public MediaId MediaId { get; set; }
    public ProductId ProductId { get; set; }
}
