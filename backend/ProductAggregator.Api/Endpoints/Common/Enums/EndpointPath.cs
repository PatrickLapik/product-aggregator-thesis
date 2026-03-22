namespace ProductAggregator.Api.Endpoints.Common.Enums;

public static class EndpointPath
{
    public const string Vendors = "vendors";
    public const string Products = "products";
    public const string Product = "products/{Id}";
    public const string Cart = "cart";
    public const string CartItem = "cart/item/{ItemId}";
    public const string Checkout = "checkout";
}
