using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;

public class ShoppingCartItem : AggregateRoot
{
    private ShoppingCartItem() { }

    public ShoppingCartItem(
        ShoppingCartItemId id,
        ProductId productId,
        ShoppingCartId shoppingCartId,
        Quantity quantity
    )
    {
        Id = id;
        ProductId = productId;
        ShoppingCartId = shoppingCartId;
        Quantity = quantity;
    }

    public ShoppingCartItemId Id { get; private set; }
    public ProductId ProductId { get; private set; }
    public ShoppingCartId ShoppingCartId { get; private set; }
    public Quantity Quantity { get; private set; }

    public ShoppingCartItem UpdateQuantity(Quantity newQuantity)
    {
        Quantity = newQuantity;
        return this;
    }
}
