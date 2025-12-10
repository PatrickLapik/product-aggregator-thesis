using System.ComponentModel.DataAnnotations.Schema;
using Riok.Mapperly.Abstractions;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("ProductVolumes")]
public class ProductVolumeEf
{
    [MapperIgnore]
    public Guid Id { get; set; }
    [MapperIgnore]
    public Guid ProductId { get; set; }
    public double? Amount { get; set; }
    public string? Unit { get; set; }
    public double? NormalizedAmount { get; set;}
    public string? NormalizedUnit { get; set; }
    [MapperIgnore]
    public ProductEF Product { get; set; } = null!;
}
