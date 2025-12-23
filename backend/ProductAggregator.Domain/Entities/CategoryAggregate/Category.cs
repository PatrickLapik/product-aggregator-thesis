using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Domain.Entities.CategoryAggregate;

public class Category : IAggregateRoot
{
    private Category() {}
    public Category(CategoryId id, CategoryName name, CategoryId? parentCategoryId = null)
    {
        Id = id;
        Name = name;
        ParentCategoryId = parentCategoryId;
    }
    public CategoryId Id { get; private set; } 
    public CategoryId? ParentCategoryId { get; private set; }
    public CategoryName Name { get; private set; } = null!;
    
    public void SetParent(CategoryId parentId)
    {
        ParentCategoryId = parentId;
    }
}