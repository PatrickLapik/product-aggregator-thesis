using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ShoppingCartAggregate;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class ShoppingCartRepository(AppDbContext context) : IShoppingCartRepository
{
    private readonly AppDbContext _context = context;

    public async Task CreateAsync(
        ShoppingCart shoppingCart,
        CancellationToken cancellationToken = default
    )
    {
        await _context.ShoppingCarts.AddAsync(shoppingCart, cancellationToken);
    }

    public async Task<ShoppingCart?> GetByIdAsync(
        ShoppingCartId shoppingCartId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .ShoppingCarts.Include(sc => sc.Items)
            .FirstOrDefaultAsync(sc => sc.Id == shoppingCartId, cancellationToken);
    }
}
