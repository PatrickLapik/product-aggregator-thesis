using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAggregator.Infrastructure.Data.Entities;

[Table("Media")]
public class MediaEF : BaseEntity
{
    public Guid Id { get; set; }
    public string Url { get; set; } = null!;
}