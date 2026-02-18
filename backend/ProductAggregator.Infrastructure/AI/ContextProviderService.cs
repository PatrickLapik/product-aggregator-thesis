using Microsoft.EntityFrameworkCore;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.AI.VendorProductMatching;
using ProductAggregator.Infrastructure.Data;

namespace ProductAggregator.Infrastructure.AI;

public class ContextProviderService(AppDbContext context)
    : IContextProviderService<VendorProductContextRequest, VendorProductContextResponse>
{
    public async Task<VendorProductContextResponse> GetContextAsync(
        VendorProductContextRequest request,
        CancellationToken cancellationToken
    )
    {
        var embedding = request.Embedding;
        var title = request.Model.Title ?? "";
        var description = request.Model.Description ?? "";
        var vendorId = request.VendorId.Value;

        var query = context.Database.SqlQuery<VendorProductContext>(
            $"""
            WITH semantic AS (
                SELECT "VendorId", "ProductId",
                ROW_NUMBER() OVER (ORDER BY "Embedding" <=> {embedding}) as rank_semantic
                FROM "VendorProducts" vp
                    WHERE vp."VendorId" != {vendorId}
                ORDER BY "Embedding" <=> {embedding}
                LIMIT 50
            ),
            title_match AS (
                SELECT "VendorId", "ProductId",
                ROW_NUMBER() OVER (ORDER BY similarity("Title", {title}) DESC) as rank_title
                FROM "VendorProducts" vp
                    WHERE vp."VendorId" != {vendorId}
                    AND "Title" IS NOT NULL
                ORDER BY similarity("Title", {title}) DESC
                LIMIT 50
            ),
            desc_match AS (
                SELECT "VendorId", "ProductId",
                ROW_NUMBER() OVER (ORDER BY similarity("Description", {description}) DESC) as rank_desc
                FROM "VendorProducts" vp
                    WHERE vp."VendorId" != {vendorId}
                    AND "Description" IS NOT NULL
                ORDER BY similarity("Description", {description}) DESC
                LIMIT 50
            ),
            all_ids AS (
                SELECT "VendorId", "ProductId" FROM semantic
                UNION
                SELECT "VendorId", "ProductId" FROM title_match
                UNION
                SELECT "VendorId", "ProductId" FROM desc_match
            )
            SELECT 
                vp."VendorId", 
                vp."ProductId", 
                COALESCE(vp."Title", '') as "Title", 
                COALESCE(vp."Description", '') as "Description", 
                COALESCE(pri."BaseAmount", 0) as "BaseAmount",
                COALESCE(mu."Unit", '') as "MeasurementUnit",
                COALESCE(ua."Amount" * mu."ConversionFactor", 0) as "MeasurementAmount",

                COALESCE(1.5 / (60 + s.rank_semantic), 0) as "SemanticRank",
                COALESCE(1.0 / (60 + t.rank_title), 0) as "TitleRank",
                COALESCE(1.0 / (60 + d.rank_desc), 0) as "DescriptionRank",
                
                (COALESCE(1.5 / (60 + s.rank_semantic), 0) +
                 COALESCE(1.0 / (60 + t.rank_title), 0) +
                 COALESCE(1.0 / (60 + d.rank_desc), 0)) as "Rank"
            FROM all_ids a
                JOIN "VendorProducts" vp ON a."VendorId" = vp."VendorId" AND a."ProductId" = vp."ProductId"
                LEFT JOIN "Products" p ON vp."ProductId" = p."Id"
                LEFT JOIN "UnitAmounts" ua ON p."Id" = ua."ProductId"
                LEFT JOIN "Prices" pri ON a."VendorId" = pri."VendorId" AND a."ProductId" = pri."ProductId"
                LEFT JOIN "MeasurementUnits" mu ON ua."MeasurementUnitId" = mu."Id"
                LEFT JOIN semantic s ON a."VendorId" = s."VendorId" AND a."ProductId" = s."ProductId"
                LEFT JOIN title_match t ON a."VendorId" = t."VendorId" AND a."ProductId" = t."ProductId"
                LEFT JOIN desc_match d ON a."VendorId" = d."VendorId" AND a."ProductId" = d."ProductId"
            ORDER BY "Rank" DESC
            LIMIT 15
            """
        );

        var candidates = await query.ToListAsync(cancellationToken);

        return new(candidates);
    }
}
