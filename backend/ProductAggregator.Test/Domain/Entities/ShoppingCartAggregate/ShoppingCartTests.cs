using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;
using ProductAggregator.Domain.Exceptions;

namespace ProductAggregator.Test.Domain.Entities.ShoppingCartAggregate;

public class ShoppingCartShould
{
    [Fact]
    public void AddItemToShoppingCart()
    {
        var shoppingCart = new ShoppingCartBuilder().Build();

        var item = new ShoppingCartItemBuilder().WithShoppingCartId(shoppingCart.Id.Value).Build();

        shoppingCart.AddItem(item);

        Assert.Single(shoppingCart.Items);
        Assert.Equal(item, shoppingCart.Items.First());
    }

    [Fact]
    public void AddQuantityToExistingItemInShoppingCart()
    {
        var shoppingCartId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        var item = new ShoppingCartItemBuilder()
            .WithShoppingCartId(shoppingCartId)
            .WithProductId(productId);

        var shoppingCart = new ShoppingCartBuilder()
            .WithId(shoppingCartId)
            .WithItem(item.WithQuantity(2).Build())
            .Build();

        shoppingCart.AddItem(item.WithQuantity(4).Build());

        Assert.Single(shoppingCart.Items);
        Assert.Equal(6, shoppingCart.Items.First().Quantity.Value);
    }

    [Fact]
    public void ThrowWhen_AddingItemToShoppingCart_And_Item_ShoppingCartId_DoesNotMatch_Carts_Id()
    {
        var shoppingCartId = Guid.NewGuid();
        var itemId = Guid.NewGuid();

        var shoppingCart = new ShoppingCartBuilder().WithId(shoppingCartId).Build();

        var item = new ShoppingCartItemBuilder().WithId(shoppingCartId).Build();

        Assert.Throws<DomainException>(() => shoppingCart.AddItem(item));
    }

    [Fact]
    public void RemoveItemIfItemExists()
    {
        var itemId = Guid.NewGuid();
        var shoppingCartId = Guid.NewGuid();

        var item = new ShoppingCartItemBuilder()
            .WithShoppingCartId(shoppingCartId)
            .WithId(itemId)
            .Build();

        var shoppingCart = new ShoppingCartBuilder().WithId(shoppingCartId).WithItem(item).Build();

        shoppingCart.RemoveItem(ShoppingCartItemId.From(itemId));

        Assert.Empty(shoppingCart.Items);
    }

    [Fact]
    public void ThrowWhenRemovingNonExistentItem()
    {
        var shoppingCartItemId = ShoppingCartItemId.From(Guid.NewGuid());

        var shoppingCart = new ShoppingCartBuilder().Build();

        Assert.Throws<DomainException>(() => shoppingCart.RemoveItem(shoppingCartItemId));
    }
}
