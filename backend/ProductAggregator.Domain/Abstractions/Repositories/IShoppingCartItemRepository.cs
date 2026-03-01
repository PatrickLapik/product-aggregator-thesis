using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;

namespace ProductAggregator.Domain.Abstractions.Repositories;

public interface IShoppingCartItemRepository
{
    Task<ShoppingCartItem?> GetByIdAsync(
        ShoppingCartItemId id,
        CancellationToken cancellationToken = default
    );
}
