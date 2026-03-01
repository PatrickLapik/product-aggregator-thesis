using ProductAggregator.Domain.Entities.ShoppingCartAggregate;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;

namespace ProductAggregator.Test.Builders;

public class ShoppingCartBuilder
{
    ShoppingCartId Id = ShoppingCartId.From(Guid.NewGuid());
    readonly List<ShoppingCartItem> Items = [];

    public ShoppingCartBuilder WithId(Guid id)
    {
        Id = ShoppingCartId.From(id);
        return this;
    }

    public ShoppingCartBuilder WithItem(ShoppingCartItem item)
    {
        Items.Add(item);
        return this;
    }

    public ShoppingCartBuilder WithItems(IEnumerable<ShoppingCartItem> items)
    {
        Items.AddRange(items);
        return this;
    }

    public ShoppingCart Build()
    {
        var shoppingCart = new ShoppingCart(Id);

        foreach (var item in Items)
        {
            shoppingCart.AddItem(item);
        }

        return shoppingCart;
    }
}
