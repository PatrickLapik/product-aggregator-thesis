using Pgvector;
using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Domain.Entities.CategoryAggregate;

public class Category : AggregateRoot
{
    private Category() { }

    public Category(
        CategoryId id,
        CategoryName name,
        Vector embedding,
        CategoryId? parentCategoryId = null
    )
    {
        Id = id;
        Name = name;
        Embedding = embedding;
        ParentCategoryId = parentCategoryId;
    }

    public CategoryId Id { get; private set; }
    public CategoryId? ParentCategoryId { get; private set; }
    public CategoryName Name { get; private set; }
    public Vector Embedding { get; private set; } = null!;

    public Category SetParent(CategoryId parentId)
    {
        ParentCategoryId = parentId;
        return this;
    }
}
