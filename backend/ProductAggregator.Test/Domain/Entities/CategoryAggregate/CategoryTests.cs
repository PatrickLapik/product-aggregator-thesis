namespace ProductAggregator.Test.Domain.Entities.CategoryAggregate;

public class CategoryShould
{
    [Fact] 
    public void CreateWithoutParentCategory()
    {
        var category = new CategoryBuilder()
            .WithParentCategoryId(null)
            .Build();
        
        Assert.Null(category.ParentCategoryId);
    }
    
    [Fact]
    public void CreateWithParetnCategory()
    {
        var parentCategory = new CategoryBuilder()
            .WithName("Parent")
            .Build();
        
        var childCategory = new CategoryBuilder()
            .WithName("Child")
            .Build();
        
        childCategory.SetParent(parentCategory.Id);
        
        Assert.Equal(parentCategory.Id, childCategory.ParentCategoryId);
    }
}