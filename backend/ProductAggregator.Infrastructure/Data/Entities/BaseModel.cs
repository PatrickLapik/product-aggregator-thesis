using Riok.Mapperly.Abstractions;

namespace ProductAggregator.Infrastructure.Data.Entities;

public class BaseEntity
{
    [MapperIgnore]
    public DateTime CreatedAt { get; set; }

    [MapperIgnore]
    public DateTime UpdatedAt { get; set; }
}