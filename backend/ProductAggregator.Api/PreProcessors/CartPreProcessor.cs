using FastEndpoints;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.ShoppingCartAggregate;

namespace ProductAggregator.Api.PreProcessors;

public class CartPreProcessor<TRequest>(IServiceScopeFactory serviceScope) : IPreProcessor<TRequest>
{
    private readonly string _cookieName = "cartId";
    private readonly IServiceScopeFactory serviceScope = serviceScope;

    public async Task PreProcessAsync(IPreProcessorContext<TRequest> context, CancellationToken ct)
    {
        using var scope = serviceScope.CreateAsyncScope();
        var _shoppingCartRepository =
            scope.ServiceProvider.GetRequiredService<IShoppingCartRepository>();
        var _uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        if (context.HttpContext.Request.Cookies.TryGetValue(_cookieName, out var cartId))
        {
            if (!Guid.TryParse(cartId, out var parsedId))
                return;

            var cartExists =
                await _shoppingCartRepository.GetByIdAsync(ShoppingCartId.From(parsedId), ct)
                != null;

            if (cartExists)
                return;
        }

        var newShoppingCart = await CartPreProcessor<TRequest>.CreateNewCartAsync(
            _shoppingCartRepository,
            ct
        );

        context.HttpContext.Response.Cookies.Append(
            _cookieName,
            newShoppingCart.Id.Value.ToString(),
            new CookieOptions { HttpOnly = true, Expires = DateTimeOffset.UtcNow.AddYears(1) }
        );

        context.HttpContext.Items[_cookieName] = newShoppingCart.Id.Value;

        await _uow.SaveChangesAsync(ct);
    }

    private static async Task<ShoppingCart> CreateNewCartAsync(
        IShoppingCartRepository _shoppingCartRepository,
        CancellationToken ct
    )
    {
        var newShoppingCart = new ShoppingCart(id: ShoppingCartId.From(Guid.NewGuid()));

        await _shoppingCartRepository.CreateAsync(newShoppingCart, ct);

        return newShoppingCart;
    }
}
