using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;

namespace ProductAggregator.Infrastructure.Data.Repositories;

public class ShoppingCartItemRepository(AppDbContext context) : IShoppingCartItemRepository
{
    private readonly AppDbContext _context = context;

    public async Task<ShoppingCartItem?> GetByIdAsync(
        ShoppingCartItemId id,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.ShoppingCartItems.FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken
        );
    }
}
