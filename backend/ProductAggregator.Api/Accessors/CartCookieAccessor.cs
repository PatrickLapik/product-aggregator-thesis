namespace ProductAggregator.Api.Accessors;

public interface ICartCookieAccessor
{
    Guid CartId { get; }
}

public class CartCookieAccessor(IHttpContextAccessor httpContextAccessor) : ICartCookieAccessor
{
    private readonly string _cookieName = "cartId";
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public Guid CartId
    {
        get
        {
            var ctx =
                _httpContextAccessor.HttpContext
                ?? throw new InvalidOperationException("No HttpContext");

            if (ctx.Items.TryGetValue(_cookieName, out var val) && val is Guid g)
                return g;

            if (
                ctx.Request.Cookies.TryGetValue(_cookieName, out var raw)
                && Guid.TryParse(raw, out var parsed)
            )
                return parsed;

            throw new InvalidOperationException("Cart cookie missing");
        }
    }
}
