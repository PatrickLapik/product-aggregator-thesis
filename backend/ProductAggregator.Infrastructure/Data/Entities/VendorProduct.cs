using System.ComponentModel.DataAnnotations.Schema;
using Pgvector;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("VendorProducts")]
public class VendorProductEF : BaseEntity
{
    public Guid VendorId { get; set; }
    public Guid ProductId { get; set; }
    public string Url { get; set; } = null!;
    public string? Sku { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public Vector Embedding { get; set; } = null!;
    public VendorEF Vendor { get; set; } = null!;
    public ProductEF Product { get; set; } = null!;
    public List<PriceEF> Prices { get; } = [];
}