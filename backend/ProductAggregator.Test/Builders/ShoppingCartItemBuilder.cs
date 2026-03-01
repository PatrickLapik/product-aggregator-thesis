using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;

namespace ProductAggregator.Test.Builders;

public class ShoppingCartItemBuilder
{
    ShoppingCartItemId Id = ShoppingCartItemId.From(Guid.NewGuid());
    ProductId ProductId = ProductId.From(Guid.NewGuid());
    ShoppingCartId ShoppingCartId = ShoppingCartId.From(Guid.NewGuid());
    Quantity Quantity = Quantity.From(1m);

    public ShoppingCartItemBuilder WithId(Guid id)
    {
        Id = ShoppingCartItemId.From(id);
        return this;
    }

    public ShoppingCartItemBuilder WithProductId(Guid id)
    {
        ProductId = ProductId.From(id);
        return this;
    }

    public ShoppingCartItemBuilder WithShoppingCartId(Guid id)
    {
        ShoppingCartId = ShoppingCartId.From(id);
        return this;
    }

    public ShoppingCartItemBuilder WithQuantity(decimal quantity)
    {
        Quantity = Quantity.From(quantity);
        return this;
    }

    public ShoppingCartItem Build()
    {
        return new ShoppingCartItem(Id, ProductId, ShoppingCartId, Quantity);
    }
}
