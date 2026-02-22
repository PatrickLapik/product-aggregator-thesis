using System.Data;
using Dapper;
using MediatR;
using Microsoft.Extensions.Options;
using ProductAggregator.Application.Common.Enums;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Application.Features.Common;
using ProductAggregator.Application.Options;

namespace ProductAggregator.Application.Features.Products.Queries.GetAll;

public record ProductsGetAllRequest(
    int? Page,
    int? Limit,
    string? Category,
    ProductSortableFields? Sort = ProductSortableFields.Title,
    SortOrder? Order = 0
) : IRequest<PaginatedResult<ProductDto>>;

public record ProductDto(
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

public class ProductsGetAllHandler(IDbConnection db, IOptions<R2Options> r2opts)
    : IRequestHandler<ProductsGetAllRequest, PaginatedResult<ProductDto>>
{
    private readonly IDbConnection _db = db;
    private readonly string ObjectBaseUrl = r2opts.Value.ObjectAccessBaseUrl;

    public async Task<PaginatedResult<ProductDto>> Handle(
        ProductsGetAllRequest request,
        CancellationToken cancellationToken
    )
    {
        if (request.Limit > 100)
            request = request with { Limit = 100 };

        var sortField = request.Sort switch
        {
            ProductSortableFields.Price => "pr.\"PriceFinalAmount\"",
            ProductSortableFields.UnitPrice => "pr.\"UnitPriceFinalAmount\"",
            ProductSortableFields.Title => "pr.\"Name\"",
            _ => "pr.\"Name\"",
        };

        var order = request.Order!.GetDisplayName();

        var sql = $"""
            SELECT COUNT(DISTINCT p."Id") AS "TotalItems",
                CEIL(COUNT(DISTINCT p."Id")::decimal / @Limit) AS "TotalPages"
            FROM "Products" p;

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
                        ORDER BY (pr."DiscountMultiplier" * pr."BaseAmount")
                    ) AS "PriceRank"
                FROM "Products" p
                LEFT JOIN "VendorProducts" vp ON vp."ProductId" = p."Id"
                LEFT JOIN "Prices" pr ON vp."ProductId" = pr."ProductId" AND vp."VendorId" = pr."VendorId"
            ),
            winning_products AS (
                SELECT *
                FROM price_ranking pr
                WHERE pr."PriceRank" = 1
                ORDER BY {sortField} {order} 
                LIMIT @Limit 
                OFFSET (@Page - 1) * @Limit
            )
            SELECT DISTINCT ON (wp."ProductId")
                wp.*,
                v."Name" AS "VendorName",
                m."Key" AS "ImageKey",
                ROUND(ua."Amount" * mu."ConversionFactor", 2) AS "VolumeAmount",
                mu."BaseUnit" AS "VolumeUnit",
                v."Name" AS "VendorName",
                (
                    SELECT STRING_AGG(v2."Name", ', ')
                    FROM "VendorProducts" vp2
                    JOIN "Vendors" v2 ON vp2."VendorId" = v2."Id"
                    WHERE vp2."ProductId" = wp."ProductId"
                      AND vp2."VendorId" != wp."VendorId"
                ) AS "OtherVendorsList"
            FROM winning_products wp
                INNER JOIN "Vendors" v ON wp."VendorId" = v."Id"
                LEFT JOIN "ProductMedia" pm ON wp."ProductId" = pm."ProductId"
                LEFT JOIN "Media" m ON pm."MediaId" = m."Id"
                LEFT JOIN "UnitAmounts" ua ON wp."ProductId" = ua."ProductId"
                LEFT JOIN "MeasurementUnits" mu ON ua."MeasurementUnitId" = mu."Id";
            """;

        using var multi = await _db.QueryMultipleAsync(sql, new { request.Page, request.Limit });

        var pagedMeta = await multi.ReadFirstAsync<PaginatedResult>();
        var productRows = (await multi.ReadAsync<ProductRow>()).ToList();

        return new PaginatedResult<ProductDto>
        {
            Items = productRows
                .Select(pr =>
                {
                    return new ProductDto(
                        Url: pr.Url,
                        Name: pr.Name,
                        ImageUrl: pr.ImageKey is not null ? $"{ObjectBaseUrl}{pr.ImageKey}" : null,
                        PriceFinalAmount: pr.PriceFinalAmount,
                        PriceBaseAmount: pr.PriceBaseAmount,
                        UnitPriceFinalAmount: pr.UnitPriceFinalAmount,
                        UnitPriceBaseAmount: pr.UnitPriceBaseAmount,
                        UnitPriceUnit: pr.VolumeUnit,
                        Vendor: pr.VendorName,
                        OtherVendors: pr.OtherVendorsList?.Split(", ").ToList() ?? [],
                        Volume: $"{pr.VolumeAmount} {pr.VolumeUnit}"
                    );
                })
                .ToList(),
            TotalPages = pagedMeta.TotalPages,
            TotalItems = pagedMeta.TotalItems,
            Page = request.Page ?? 1,
            Limit = request.Limit ?? 20,
        };
    }
}

public class ProductRow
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
