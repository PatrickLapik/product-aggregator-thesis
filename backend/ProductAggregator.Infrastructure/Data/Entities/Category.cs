using System.ComponentModel.DataAnnotations.Schema;
using Pgvector;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("Categories")]
public class CategoryEF : BaseEntity
{
    public Guid Id { get; set; }
    public string Name { get; set;} = null!;
    public Vector Embedding { get; set; } = null!;
    public Guid? ParentCategoryId { get; set; }
    public CategoryEF? ParentCategory { get; set; }
    public List<ProductEF> Products { get; } = [];
}