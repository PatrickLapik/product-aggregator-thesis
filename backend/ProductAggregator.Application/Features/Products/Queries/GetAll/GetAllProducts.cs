using System.Data;
using Dapper;
using MediatR;
using Microsoft.Extensions.Options;
using ProductAggregator.Application.Common.Enums;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Application.Features.Common;
using ProductAggregator.Application.Options;

namespace ProductAggregator.Application.Features.Products.Queries.GetAll;

public record GetAllProductsRequest(
    int? Page,
    int? Limit,
    string? Category,
    string? Search,
    ProductSortableFields? Sort = ProductSortableFields.Title,
    SortOrder? Order = SortOrder.Asc
) : IRequest<PaginatedResult<ProductDto>>;

public record ProductDto(
    Guid ProductId,
    string Url,
    string Name,
    string? ImageUrl,
    decimal PriceFinalAmount,
    decimal PriceBaseAmount,
    decimal UnitPriceFinalAmount,
    decimal UnitPriceBaseAmount,
    string UnitPriceUnit,
    string Vendor,
    List<string> OtherVendors,
    string Volume
);

public class GetAllProductsHandler(IDbConnection db, IOptions<R2Options> r2opts)
    : IRequestHandler<GetAllProductsRequest, PaginatedResult<ProductDto>>
{
    private readonly IDbConnection _db = db;
    private readonly string ObjectBaseUrl = r2opts.Value.ObjectAccessBaseUrl;

    public async Task<PaginatedResult<ProductDto>> Handle(
        GetAllProductsRequest request,
        CancellationToken cancellationToken
    )
    {
        if (request.Limit > 100)
            request = request with { Limit = 100 };

        var sortField = request.Sort switch
        {
            ProductSortableFields.Price => "wp.\"PriceFinalAmount\"",
            ProductSortableFields.UnitPrice => "wp.\"UnitPriceFinalAmount\"",
            ProductSortableFields.Title => "wp.\"Name\"",
            ProductSortableFields.Importance => null,
            _ => "wp.\"Name\"",
        };

        var order = request.Order?.GetDisplayName() ?? "Asc";

        if (request.Sort == ProductSortableFields.Importance)
            order = null;

        var orderByClause = $"{sortField} {(order is not null ? order + "," : "")}";

        var sql = $"""
            WITH price_ranking AS (
                SELECT vp."ProductId",
                    vp."Url",
                    vp."Title" AS "Name",
                    pr."BaseAmount" AS "PriceBaseAmount",
                    pr."DiscountMultiplier",
                    ROUND(pr."DiscountMultiplier" * pr."BaseAmount", 2) AS "PriceFinalAmount",
                    pr."UnitPrice" AS "UnitPriceBaseAmount",
                    ROUND(pr."UnitPrice" * pr."DiscountMultiplier", 2) AS "UnitPriceFinalAmount",
                    vp."VendorId",
                    ROW_NUMBER() OVER(
                        PARTITION BY p."Id"
                        ORDER BY (pr."DiscountMultiplier" * pr."BaseAmount"), vp."VendorId"
                    ) AS "PriceRank"
                FROM "Products" p
                LEFT JOIN "VendorProducts" vp ON vp."ProductId" = p."Id"
                LEFT JOIN "Prices" pr ON vp."ProductId" = pr."ProductId" AND vp."VendorId" = pr."VendorId" AND pr."ValidTo" IS NULL
                ORDER BY p."Id"
            ),
            winning_products AS (
                SELECT *
                FROM price_ranking pr
                WHERE pr."PriceRank" = 1
            )
            SELECT
                wp.*,
                v."Name" AS "VendorName",
                m."Key" AS "ImageKey",
                COUNT(*) OVER() AS "TotalItems",
                CEIL(COUNT(*) OVER()::decimal / @Limit) AS "TotalPages",
                ROUND(ua."Amount" * mu."ConversionFactor", 3) AS "VolumeAmount",
                mu."BaseUnit" AS "VolumeUnit",
                v."Name" AS "VendorName",
                (
                    SELECT STRING_AGG(v2."Name", ', ' ORDER BY pr2."BaseAmount" * pr2."DiscountMultiplier" DESC)
                    FROM "VendorProducts" vp2
                    JOIN "Vendors" v2 ON vp2."VendorId" = v2."Id"
                    LEFT JOIN "Prices" pr2 ON vp2."ProductId" = pr2."ProductId"
                     AND vp2."VendorId" = pr2."VendorId" 
                     AND pr2."ValidTo" IS NULL
                    WHERE vp2."ProductId" = wp."ProductId"
                      AND vp2."VendorId" != wp."VendorId"
                ) AS "OtherVendorsList"
            FROM winning_products wp
                INNER JOIN "Vendors" v ON wp."VendorId" = v."Id"
                LEFT JOIN "ProductMedia" pm ON wp."ProductId" = pm."ProductId"
                LEFT JOIN "Media" m ON pm."MediaId" = m."Id"
                LEFT JOIN "UnitAmounts" ua ON wp."ProductId" = ua."ProductId"
                LEFT JOIN "MeasurementUnits" mu ON ua."MeasurementUnitId" = mu."Id"
            WHERE (
                    @Search IS NULL 
                    OR similarity(wp."Name", @Search) > 0.5
                    OR word_similarity(@Search, wp."Name") > 0.5
                )
            ORDER BY 
                {orderByClause}
                CASE WHEN @Search IS NOT NULL THEN
                    GREATEST(
                        similarity(wp."Name", @Search),
                        word_similarity(@Search, wp."Name")
                    )
                    END DESC,
                wp."ProductId"
            LIMIT @Limit 
            OFFSET (@Page - 1) * @Limit;
            """;

        var productRows = await _db.QueryAsync<ProductRow>(
            sql,
            new
            {
                request.Page,
                request.Limit,
                request.Search,
            }
        );

        return new PaginatedResult<ProductDto>
        {
            Items = productRows
                .Select(pr =>
                {
                    return new ProductDto(
                        ProductId: pr.ProductId,
                        Url: pr.Url,
                        Name: pr.Name,
                        ImageUrl: pr.ImageKey is not null ? $"{ObjectBaseUrl}/{pr.ImageKey}" : null,
                        PriceFinalAmount: pr.PriceFinalAmount,
                        PriceBaseAmount: pr.PriceBaseAmount,
                        UnitPriceFinalAmount: pr.UnitPriceFinalAmount,
                        UnitPriceBaseAmount: pr.UnitPriceBaseAmount,
                        UnitPriceUnit: pr.VolumeUnit,
                        Vendor: pr.VendorName,
                        OtherVendors: pr.OtherVendorsList?.Split(", ").ToList() ?? [],
                        Volume: $"{pr.VolumeAmount?.ToString("0.00")} {pr.VolumeUnit}"
                    );
                })
                .ToList(),
            TotalPages = productRows.FirstOrDefault()?.TotalPages ?? 0,
            TotalItems = productRows.FirstOrDefault()?.TotalItems ?? 0,
            Page = request.Page ?? 1,
            Limit = request.Limit ?? 20,
        };
    }
}

public class ProductRow : PaginatedResult
{
    public Guid ProductId { get; set; }
    public string Url { get; set; } = "";
    public string Name { get; set; } = "";
    public string? ImageKey { get; set; }
    public decimal PriceBaseAmount { get; set; }
    public decimal PriceFinalAmount { get; set; }
    public decimal UnitPriceBaseAmount { get; set; }
    public decimal UnitPriceFinalAmount { get; set; }
    public decimal? VolumeAmount { get; set; }
    public string VolumeUnit { get; set; } = null!;
    public string VendorName { get; set; } = null!;
    public string? OtherVendorsList { get; set; }
}
