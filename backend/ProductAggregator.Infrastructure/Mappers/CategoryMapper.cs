using ProductAggregator.Domain.Entities.CategoryAggregate;
using ProductAggregator.Infrastructure.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace ProductAggregator.Infrastructure.Mappers;

[Mapper]
public partial class CategoryMapper
{
    [MapperIgnoreSource(nameof(CategoryEF.Products))]
    [MapperIgnoreSource(nameof(CategoryEF.ParentCategory))]
    [MapperIgnoreSource(nameof(CategoryEF.Embedding))]
    public partial Category ToAggregate(CategoryEF ef);
    [MapperIgnoreTarget(nameof(CategoryEF.ParentCategory))]
    [MapperIgnoreTarget(nameof(CategoryEF.Embedding))]
    public partial CategoryEF ToEF(Category aggregate);
    private static CategoryId MapCategoryId(Guid id) => CategoryId.From(id);
}