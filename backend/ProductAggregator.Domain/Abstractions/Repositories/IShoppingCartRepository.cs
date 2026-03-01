using ProductAggregator.Domain.Entities.ShoppingCartAggregate;

namespace ProductAggregator.Domain.Abstractions.Repositories;

public interface IShoppingCartRepository
{
    public Task<ShoppingCart?> GetByIdAsync(
        ShoppingCartId shoppingCartId,
        CancellationToken cancellationToken = default
    );

    public Task CreateAsync(
        ShoppingCart shoppingCart,
        CancellationToken cancellationToken = default
    );
}
