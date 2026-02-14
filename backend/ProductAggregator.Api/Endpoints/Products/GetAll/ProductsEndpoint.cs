using System.ComponentModel;
using FastEndpoints;
using MediatR;
using ProductAggregator.Api.Endpoints.Common.Dto;
using ProductAggregator.Application.Features.Common;
using ProductAggregator.Application.Features.Products.Queries.GetAll;

namespace ProductAggregator.Api.Endpoints.Products.GetAll;

public class ProductsRequest
{
    [DefaultValue(1)]
    public int? Page { get; init; } = 1;

    [DefaultValue(20)]
    public int? Limit { get; init; } = 20;
    public string? Category { get; init; }
}

[DisplayName("ProductListItem")]
public class ProductsResponse
{
    public string Name { get; init; } = null!;
    public string Url { get; init; } = null!;
    public string? ImageUrl { get; init; }
    public decimal BestPrice { get; init; }
    public decimal BestPriceBaseAmount { get; init; }
    public string BestPriceVendor { get; init; } = null!;
    public List<string> OtherVendors { get; init; } = [];
    public string Volume { get; init; } = null!;
    public string UnitPrice { get; init; } = null!;
}

public class GetAllProductsEndpoint(IMediator mediator)
    : Endpoint<ProductsRequest, PaginationResponse<ProductsResponse>>
{
    private readonly IMediator _mediator = mediator;

    public override void Configure()
    {
        Get(EndpointPath.Products);
        Options(s =>
        {
            s.WithName("GetAllProducts").WithSummary("Get all products");
        });
        AllowAnonymous();
        ResponseCache(60);
    }

    public override async Task HandleAsync(ProductsRequest req, CancellationToken ct)
    {
        var products = await _mediator.Send(
            new ProductsGetAllRequest(req.Page, req.Limit, req.Category),
            ct
        );

        await Send.OkAsync(products.ToResponse(), cancellation: ct);
    }
}

public static class ProductsResponseMapper
{
    public static PaginationResponse<ProductsResponse> ToResponse(
        this PaginatedResult<ProductDto>? dto
    )
    {
        return new PaginationResponse<ProductsResponse>
        {
            Page = dto?.Page ?? 1,
            TotalPages = dto?.TotalPages ?? 1,
            TotalItems = dto?.TotalItems ?? 0,
            Items =
                dto?.Items?.Select(p =>
                    {
                        return new ProductsResponse
                        {
                            Url = p.Url,
                            Name = p.Name,
                            ImageUrl = p.ImageUrl,
                            BestPrice = p.BestPrice,
                            BestPriceBaseAmount = p.BestPriceBaseAmount,
                            BestPriceVendor = p.BestPriceVendor,
                            OtherVendors =
                            [
                                .. p
                                    .OtherVendors.Where(n => n != p.BestPriceVendor)
                                    .Where(n => n != "Unknown")
                                    .Distinct(),
                            ],
                            Volume = p.Volume,
                            UnitPrice = p.UnitPrice,
                        };
                    })
                    .ToList()
                ?? [],
        };
    }
}
