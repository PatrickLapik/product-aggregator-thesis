using FastEndpoints;

namespace ProductAggregator.Api.PreProcessors;

public class CartPreProcessor<TRequest>() : IPreProcessor<TRequest>
{
    private readonly string _cookieName = "cartId";

    public async Task PreProcessAsync(IPreProcessorContext<TRequest> context, CancellationToken ct)
    {
        if (context.HttpContext.Request.Cookies.TryGetValue(_cookieName, out var cartId))
        {
            if (Guid.TryParse(cartId, out var _))
                return;
        }

        var generetedCartId = Guid.NewGuid();

        context.HttpContext.Response.Cookies.Append(
            _cookieName,
            generetedCartId.ToString(),
            new CookieOptions { HttpOnly = true, Expires = DateTimeOffset.UtcNow.AddYears(1) }
        );

        context.HttpContext.Items[_cookieName] = generetedCartId;
    }
}
