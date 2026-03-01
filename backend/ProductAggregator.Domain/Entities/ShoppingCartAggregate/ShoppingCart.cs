using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;
using ProductAggregator.Domain.Exceptions;

namespace ProductAggregator.Domain.Entities.ShoppingCartAggregate;

public class ShoppingCart : AggregateRoot
{
    private ShoppingCart() { }

    public ShoppingCart(ShoppingCartId id)
    {
        Id = id;
    }

    public ShoppingCartId Id { get; private set; }

    public List<ShoppingCartItem> Items { get; private set; } = [];

    public ShoppingCart AddItem(ShoppingCartItem item)
    {
        if (item.ShoppingCartId != Id)
            throw new DomainException("Item's shopping cart id does not match");

        var existingItem = Items.FirstOrDefault(i => i.ProductId == item.ProductId);

        if (existingItem is not null)
        {
            var newQuantity = Quantity.From(existingItem.Quantity.Value + item.Quantity.Value);

            existingItem.UpdateQuantity(newQuantity);
            return this;
        }

        Items.Add(item);
        return this;
    }

    public ShoppingCart RemoveItem(ShoppingCartItemId itemId)
    {
        var item =
            Items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new DomainException("Item not found in shopping cart");

        Items.Remove(item);
        return this;
    }
}
