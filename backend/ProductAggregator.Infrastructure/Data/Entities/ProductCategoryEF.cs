using System.ComponentModel.DataAnnotations.Schema;
using ProductAggregator.Domain.Entities.CategoryAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("ProductCategories")]
public class ProductCategoryEF
{
    public ProductId ProductId { get; set; }
    public CategoryId CategoryId { get; set; }
}
