using ProductAggregator.Domain.Entities.CategoryAggregate;

namespace ProductAggregator.Test.Domain.Entities.CategoryAggregate;

public class CategoryNameShould
{
    [Fact]
    public void ThrowWhenNameIsEmpty()
    {
        Assert.Throws<ValueObjectValidationException>(() => CategoryName.From(" "));
    }
    
    [Fact]
    public void CreateWhenNameIsValid()
    {
        var categoryName = CategoryName.From("Valid Category Name");
        Assert.Equal("Valid Category Name", categoryName.Value); 
    }
    
    [Fact]
    public void CapitalizeEachWordInName()
    {
        var categoryName = CategoryName.From("electronics and gadgets");
        Assert.Equal("Electronics And Gadgets", categoryName.Value);
    }
}