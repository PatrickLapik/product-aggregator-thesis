using System.Data;
using Dapper;
using MediatR;
using Microsoft.Extensions.Options;
using ProductAggregator.Application.Options;

namespace ProductAggregator.Application.Features.Checkout.Queries.GetSummary;

public record GetSummaryRequest(Guid ShoppingCartId) : IRequest<ShoppingCartSummaryDto>;

public record ShoppingCartSummaryDto(
    List<CartItemDto> CartItems,
    List<VendorSummaryDto> VendorSummaries
);

public record CartItemDto(
    Guid CartItemId,
    decimal Quantity,
    string Name,
    string? ImageUrl,
    List<CartItemVendorDto> Vendors
);

public record CartItemVendorDto(
    Guid VendorId,
    string VendorName,
    int VendorRank,
    CartItemMatchType MatchType,
    Guid ProductId,
    string ProductName,
    string ProductUrl,
    string? ImageUrl,
    string BaseUnit,
    decimal? PriceBaseAmount,
    decimal? PriceFinalAmount,
    decimal? UnitPriceBaseAmount,
    decimal? UnitPriceFinalAmount
);

public record VendorSummaryDto(
    Guid VendorId,
    string VendorName,
    int VendorRank,
    int CoveredItems,
    int TotalItems,
    int ExactCount,
    int SubstituteCount,
    decimal TotalCost
);

public class GetSummaryHandler(IDbConnection db, IOptions<R2Options> options)
    : IRequestHandler<GetSummaryRequest, ShoppingCartSummaryDto>
{
    private readonly IDbConnection _db = db;
    private readonly string _objectAccessBaseUrl = options.Value.ObjectAccessBaseUrl;

    public async Task<ShoppingCartSummaryDto> Handle(
        GetSummaryRequest request,
        CancellationToken cancellationToken
    )
    {
        var sql = """ 
            WITH cart_items AS (
                SELECT sci.*
                FROM "ShoppingCarts" sc
                JOIN "ShoppingCartItems" sci ON sc."Id" = sci."ShoppingCartId"
                WHERE sc."Id" = @CartId
            ),
            exact_matches AS (
                SELECT DISTINCT ON (v."Id", ci."ProductId")
                    vp."ProductId",
                    v."Id" AS "VendorId",
                    ci."Id" AS "CartItemId",
                    ci."Quantity",
                    'exact'::text   AS "MatchType"
                FROM cart_items ci
                CROSS JOIN "Vendors" v
                JOIN LATERAL (
                    SELECT vp.*
                    FROM "VendorProducts" vp
                    WHERE vp."VendorId"  = v."Id"
                      AND vp."ProductId" = ci."ProductId"
                    LIMIT 1
                ) vp ON true
                ORDER BY v."Id", ci."ProductId"
            ),
            missing AS (
                SELECT
                    v."Id"  AS "VendorId",
                    ci."Id" AS "CartItemId",
                    ci."ProductId",
                    ci."Quantity"
                FROM cart_items ci
                CROSS JOIN "Vendors" v
                WHERE NOT EXISTS (
                    SELECT 1 FROM exact_matches em
                    WHERE em."VendorId"  = v."Id"
                      AND em."ProductId" = ci."ProductId"
                )
            ),
            reference_vp AS (
                SELECT DISTINCT ON (vp."ProductId")
                    vp."ProductId",
                    vp."Embedding",
                    vp."Title",
                    mu."BaseUnit"
                FROM "VendorProducts" vp
                LEFT JOIN "UnitAmounts" ua ON ua."ProductId" = vp."ProductId"
                LEFT JOIN "MeasurementUnits" mu ON mu."Id" = ua."MeasurementUnitId"
                WHERE vp."ProductId" IN (SELECT "ProductId" FROM missing)
                ORDER BY vp."ProductId"
            ),
            semantic_candidates AS (
                SELECT
                    m."VendorId",
                    m."ProductId" AS "CartProductId",
                    m."CartItemId",
                    m."Quantity",
                    lat."ProductId" AS "SubProductId",
                    ROW_NUMBER() OVER (
                        PARTITION BY m."VendorId", m."ProductId"
                        ORDER BY lat."VectorDistance"
                    ) AS "RankSemantic"
                FROM missing m
                JOIN reference_vp re ON re."ProductId" = m."ProductId"
                JOIN LATERAL (
                    SELECT
                        vp."ProductId",
                        vp."Embedding" <=> re."Embedding" AS "VectorDistance"
                    FROM "VendorProducts" vp
                    WHERE vp."VendorId"   = m."VendorId"
                      AND vp."ProductId" <> m."ProductId"

                    ORDER BY "VectorDistance"
                    LIMIT 60
                ) lat ON true
            ),
            title_candidates AS (
                SELECT
                    m."VendorId",
                    m."ProductId" AS "CartProductId",
                    lat."ProductId" AS "SubProductId",
                    ROW_NUMBER() OVER (
                        PARTITION BY m."VendorId", m."ProductId"
                        ORDER BY lat."TitleSimilarity" DESC
                    ) AS "RankTitle"
                FROM missing m
                JOIN reference_vp re ON re."ProductId" = m."ProductId"
                JOIN LATERAL (
                    SELECT
                        vp."ProductId",
                        SIMILARITY(vp."Title", re."Title") AS "TitleSimilarity"
                    FROM "VendorProducts" vp
                    WHERE vp."VendorId"   = m."VendorId"
                      AND vp."ProductId" <> m."ProductId"
                      AND SIMILARITY(vp."Title", re."Title") > 0.1
                    ORDER BY "TitleSimilarity" DESC
                    LIMIT 60
                ) lat ON true
            ),
            all_candidates AS (
                SELECT "VendorId", "CartProductId", "SubProductId" FROM semantic_candidates
                UNION
                SELECT "VendorId", "CartProductId", "SubProductId" FROM title_candidates
            ),
            rrf_scored AS (
                SELECT
                    ac."VendorId",
                    ac."CartProductId",
                    ac."SubProductId",
                    (
                        COALESCE(1.0 / (60 + sc."RankSemantic"), 0) +
                        COALESCE(1.0 / (60 + tc."RankTitle"),    0)
                    ) AS "RRFScore"
                FROM all_candidates ac
                LEFT JOIN semantic_candidates sc
                    ON sc."VendorId"      = ac."VendorId"
                   AND sc."CartProductId" = ac."CartProductId"
                   AND sc."SubProductId"  = ac."SubProductId"
                LEFT JOIN title_candidates tc
                    ON tc."VendorId"      = ac."VendorId"
                   AND tc."CartProductId" = ac."CartProductId"
                   AND tc."SubProductId"  = ac."SubProductId"
            ),
            substitute_matches AS (
                SELECT DISTINCT ON (rrf."VendorId", rrf."CartProductId")
                    vp."ProductId",
                    rrf."VendorId",
                    m."CartItemId",       -- from missing, not semantic_candidates
                    m."Quantity",
                    'substitute'::text AS "MatchType"
                FROM rrf_scored rrf
                JOIN missing m
                    ON m."VendorId"   = rrf."VendorId"
                   AND m."ProductId"  = rrf."CartProductId"
                JOIN "VendorProducts" vp
                    ON vp."VendorId"  = rrf."VendorId"
                   AND vp."ProductId" = rrf."SubProductId"
                ORDER BY rrf."VendorId", rrf."CartProductId", rrf."RRFScore" DESC
            ),
            combined AS (
                SELECT * FROM exact_matches
                UNION ALL
                SELECT * FROM substitute_matches
            ),
            vendor_totals AS (
                SELECT
                    c."VendorId",
                    v."Name"                                                    AS "VendorName",
                    COUNT(DISTINCT c."CartItemId")                              AS "CoveredItems",
                    (SELECT COUNT(*) FROM cart_items)                           AS "TotalItems",
                    COUNT(*) FILTER (WHERE c."MatchType" = 'exact')             AS "ExactCount",
                    COUNT(*) FILTER (WHERE c."MatchType" = 'substitute')        AS "SubstituteCount",
                    SUM(ROUND(pr."BaseAmount" * pr."DiscountMultiplier", 2) * c."Quantity") AS "TotalCost"
                FROM combined c
                JOIN "Vendors" v ON v."Id" = c."VendorId"
                LEFT JOIN "Prices" pr
                    ON pr."ProductId" = c."ProductId"
                   AND pr."VendorId"  = c."VendorId"
                   AND pr."ValidTo" IS NULL
                GROUP BY c."VendorId", v."Name"
            ),
            vendor_ranked AS (
                SELECT *,
                    RANK() OVER (ORDER BY "CoveredItems" DESC, "TotalCost") AS "VendorRank"
                FROM vendor_totals
            )
            SELECT
                c."CartItemId",
                c."Quantity",
                ci_t."Title"   AS "CartItemName",
                ci_t."Key"      AS "CartItemImageKey",

                vt."VendorId",
                vt."VendorName",
                vt."VendorRank",
                vt."CoveredItems",
                vt."TotalItems",
                vt."ExactCount",
                vt."SubstituteCount",
                vt."TotalCost",

                c."MatchType",
                vp."ProductId",
                vp."Url" AS "ProductUrl",
                vp."Title" AS "Name",
                m."Key" AS "ProductImageKey",
                mu."BaseUnit" AS "BaseUnit",
                pr."BaseAmount"                                             AS "PriceBaseAmount",
                ROUND(pr."BaseAmount" * pr."DiscountMultiplier", 2)         AS "PriceFinalAmount",
                pr."UnitPrice"                                              AS "UnitPriceBaseAmount",
                ROUND(pr."UnitPrice"  * pr."DiscountMultiplier", 2)         AS "UnitPriceFinalAmount"
            FROM vendor_ranked vt
            JOIN combined c ON c."VendorId" = vt."VendorId"
            JOIN "ShoppingCartItems" sci ON sci."Id" = c."CartItemId"
            LEFT JOIN LATERAL (
                SELECT m."Key"
                FROM "ProductMedia" pm
                JOIN "Media" m ON m."Id" = pm."MediaId"
                WHERE pm."ProductId" = c."ProductId"
                LIMIT 1
            ) m ON true
            LEFT JOIN LATERAL (
                SELECT
                    vp2."Title",
                    m2."Key",
                    ROUND(pr2."BaseAmount" * pr2."DiscountMultiplier") AS "PriceBaseAmount"
                FROM "VendorProducts" vp2
                JOIN "Prices" pr2 ON vp2."ProductId" = pr2."ProductId"
                    AND vp2."VendorId" = pr2."VendorId"
                    AND pr2."ValidTo" IS NULL
                LEFT JOIN "ProductMedia" pm2 ON pm2."ProductId" = vp2."ProductId"
                LEFT JOIN "Media" m2 ON pm2."MediaId" = m2."Id"
                WHERE vp2."ProductId" = sci."ProductId"
                ORDER BY "PriceBaseAmount"
                LIMIT 1
            ) ci_t ON true
            JOIN "VendorProducts" vp
                ON vp."ProductId" = c."ProductId"
               AND vp."VendorId"  = c."VendorId"
            LEFT JOIN "Prices" pr
                ON pr."ProductId" = c."ProductId"
               AND pr."VendorId"  = c."VendorId"
               AND pr."ValidTo" IS NULL
            LEFT JOIN "UnitAmounts" ua
                ON ua."ProductId" = c."ProductId"
            LEFT JOIN "MeasurementUnits" mu
                ON mu."Id" = ua."MeasurementUnitId"
            ORDER BY c."CartItemId", vt."VendorRank";
            """;

        var cartItemDict = new Dictionary<Guid, CartItemDto>();
        var vendorSummaryDict = new Dictionary<Guid, VendorSummaryDto>();

        await _db.QueryAsync<CartItemRow, VendorSummaryRow, CartItemVendorMatchRow, CartItemRow>(
            sql,
            (itemRow, vendorRow, matchRow) =>
            {
                if (!vendorSummaryDict.ContainsKey(vendorRow.VendorId))
                {
                    vendorSummaryDict[vendorRow.VendorId] = new VendorSummaryDto(
                        VendorId: vendorRow.VendorId,
                        VendorName: vendorRow.VendorName,
                        VendorRank: vendorRow.VendorRank,
                        CoveredItems: vendorRow.CoveredItems,
                        TotalItems: vendorRow.TotalItems,
                        ExactCount: vendorRow.ExactCount,
                        SubstituteCount: vendorRow.SubstituteCount,
                        TotalCost: vendorRow.TotalCost
                    );
                }

                if (!cartItemDict.TryGetValue(itemRow.CartItemId, out var existingItem))
                {
                    existingItem = new CartItemDto(
                        CartItemId: itemRow.CartItemId,
                        Quantity: itemRow.Quantity,
                        Name: itemRow.CartItemName,
                        ImageUrl: string.IsNullOrEmpty(itemRow.CartItemImageKey)
                            ? null
                            : new UriBuilder(_objectAccessBaseUrl)
                            {
                                Path = itemRow.CartItemImageKey,
                            }.Uri.ToString(),
                        Vendors: []
                    );
                    cartItemDict[itemRow.CartItemId] = existingItem;
                }

                existingItem.Vendors.Add(
                    new CartItemVendorDto(
                        BaseUnit: matchRow.BaseUnit,
                        ImageUrl: string.IsNullOrEmpty(matchRow.ProductImageKey)
                            ? null
                            : new UriBuilder(_objectAccessBaseUrl)
                            {
                                Path = matchRow.ProductImageKey,
                            }.Uri.ToString(),
                        ProductName: matchRow.Name,
                        VendorId: vendorRow.VendorId,
                        VendorName: vendorRow.VendorName,
                        VendorRank: vendorRow.VendorRank,
                        MatchType: matchRow.MatchType,
                        ProductId: matchRow.ProductId,
                        ProductUrl: matchRow.ProductUrl,
                        PriceBaseAmount: matchRow.PriceBaseAmount,
                        PriceFinalAmount: matchRow.PriceFinalAmount,
                        UnitPriceBaseAmount: matchRow.UnitPriceBaseAmount,
                        UnitPriceFinalAmount: matchRow.UnitPriceFinalAmount
                    )
                );

                return itemRow;
            },
            param: new { CartId = request.ShoppingCartId },
            splitOn: "VendorId, MatchType"
        );

        return new ShoppingCartSummaryDto(
            CartItems: cartItemDict.Values.ToList(),
            VendorSummaries: vendorSummaryDict.Values.OrderBy(v => v.VendorRank).ToList()
        );
    }
}

public class CartItemRow
{
    public Guid CartItemId { get; set; }
    public decimal Quantity { get; set; }
    public string CartItemName { get; set; } = null!;
    public string? CartItemImageKey { get; set; }
}

public class VendorSummaryRow
{
    public Guid VendorId { get; set; }
    public string VendorName { get; set; } = null!;
    public int VendorRank { get; set; }
    public int CoveredItems { get; set; }
    public int TotalItems { get; set; }
    public int ExactCount { get; set; }
    public int SubstituteCount { get; set; }
    public decimal TotalCost { get; set; }
}

public class CartItemVendorMatchRow
{
    public CartItemMatchType MatchType { get; set; }
    public Guid ProductId { get; set; }
    public string ProductUrl { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string BaseUnit { get; set; } = null!;
    public string? ProductImageKey { get; set; }
    public decimal? PriceBaseAmount { get; set; }
    public decimal? PriceFinalAmount { get; set; }
    public decimal? UnitPriceBaseAmount { get; set; }
    public decimal? UnitPriceFinalAmount { get; set; }
}

public enum CartItemMatchType
{
    Exact,
    Substitute,
}
