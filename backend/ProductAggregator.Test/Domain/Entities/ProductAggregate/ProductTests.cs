using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Test.Domain.Entities.ProductAggregate;

public class ProdcutShould
{
    [Fact]
    public void CreateWhenValidGuidAndEan()
    {
        var guid = Guid.NewGuid();

        var product = new ProductBuilder().WithId(guid).Build();

        Assert.Equal(guid, product.Id.Value);
    }

    [Fact]
    public void CreateWhenEmptyEan()
    {
        var guid = Guid.NewGuid();

        var product = new ProductBuilder().WithId(guid).WithEan(null).Build();

        Assert.Equal(guid, product.Id.Value);
        Assert.Null(product.Ean);
    }

    [Fact]
    public void UpdateWhenEanIsEmptyAndNewOneIsComing()
    {
        var guid = Guid.NewGuid();
        var ean = "2710831000008";

        var product = new ProductBuilder().WithId(guid).WithEan(null).Build();

        var incomingNewProduct = new ProductBuilder().WithEan(ean).Build();

        product.UpdateMissingData(incomingNewProduct);

        Assert.Equal(ean, product.Ean?.Value);
        Assert.Equal(guid, product.Id.Value);
    }

    [Fact]
    public void AddMetaIfMetaIsEmpty()
    {
        var origin = "Eestimaa";

        var meta = new ProductMetaBuilder().WithOrigin(origin).Build();

        var prodcut = new ProductBuilder().WithMeta(null).Build();

        var incomingProduct = new ProductBuilder().WithMeta(meta).Build();

        prodcut.UpdateMissingData(incomingProduct);

        Assert.Equal(origin, prodcut?.Meta?.Origin);
        Assert.NotNull(prodcut?.Meta);
    }

    [Fact]
    public void AddUpdateSomeMetaIfAFieldIsNull()
    {
        var origin = "Eestimaa";
        var allergen = "Hobune";

        var meta = ProductMetaBuilder.Empty().WithAllergens(allergen);

        var prodcut = new ProductBuilder().WithMeta(meta.Build()).Build();

        var incomingProduct = new ProductBuilder()
            .WithMeta(meta.WithOrigin(origin).Build())
            .Build();

        prodcut.UpdateMissingData(incomingProduct);

        Assert.Equal(origin, prodcut?.Meta?.Origin);
        Assert.Equal(allergen, prodcut?.Meta?.Allergens);
        Assert.NotNull(prodcut?.Meta);
    }

    [Fact]
    public void AddNutritionIfNutritionIsNull()
    {
        var nutrition = new ProductNutritionBuilder().Build();

        var product = new ProductBuilder().WithNutrition(null).Build();

        var incomingProduct = new ProductBuilder().WithNutrition(nutrition).Build();

        product.UpdateMissingData(incomingProduct);

        Assert.NotNull(product.Nutrition);
        Assert.Equal(nutrition, product.Nutrition);
    }

    [Fact]
    public void UpdateOneNullNutritionField()
    {
        var nutrition = ProductNutritionBuilder.Empty().WithCalories(200);

        var product = new ProductBuilder().WithNutrition(nutrition.Build()).Build();

        var carbs = 12;
        var fat = 1;

        var incomingProduct = new ProductBuilder()
            .WithNutrition(nutrition.WithCarbs(carbs).WithFat(fat).Build())
            .Build();

        product.UpdateMissingData(incomingProduct);

        Assert.NotNull(product.Nutrition);
        Assert.Equal(carbs, product.Nutrition.Carbohydrates?.Value);
        Assert.Equal(fat, product.Nutrition.Fat?.Value);
    }
}
