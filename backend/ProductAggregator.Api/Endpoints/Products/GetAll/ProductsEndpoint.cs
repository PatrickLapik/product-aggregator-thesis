namespace ProductAggregator.Api.Endpoints.Products.GetAll;

public class ProductsRequest
{
    public string? Category { get; init; }
}

public class ProductsResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string? ImageUrl { get; init; }
    public decimal BestPrice { get; init; }
    public decimal UnitPrice { get; init; }
}
