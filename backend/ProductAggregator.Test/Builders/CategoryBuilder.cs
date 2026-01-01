using Pgvector;
using ProductAggregator.Domain.Entities.CategoryAggregate;

namespace ProductAggregator.Test.Builders;

public class CategoryBuilder
{
    CategoryId Id = CategoryId.From(Guid.NewGuid());
    CategoryName Name = CategoryName.From("Default Category Name");
    Vector Embedding = new(new ReadOnlyMemory<float>());
    CategoryId? ParentCategoryId = null;

    public CategoryBuilder WithId(Guid id)
    {
        Id = CategoryId.From(id);
        return this;
    }

    public CategoryBuilder WithName(ReadOnlyMemory<float> vector)
    {
        Embedding = new(vector);
        return this;
    }

    public CategoryBuilder WithName(string name)
    {
        Name = CategoryName.From(name);
        return this;
    }
    
    public CategoryBuilder WithParentCategoryId(Guid? parentCategoryId)
    {
        ParentCategoryId = parentCategoryId is null ? null : CategoryId.From(parentCategoryId.Value);
        return this;
    }

    public Category Build()
    {
        return new Category(
            Id,
            Name,
            Embedding,
            ParentCategoryId
        );
    }
}