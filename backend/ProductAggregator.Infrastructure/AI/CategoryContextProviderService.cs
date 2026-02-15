using Microsoft.EntityFrameworkCore;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.AI.ProductCategorization;
using ProductAggregator.Infrastructure.Data;

namespace ProductAggregator.Infrastructure.AI;

public class CategoryContextProviderService(AppDbContext context)
    : IContextProviderService<
        ProductCategorizationContextRequest,
        ProductCategorizationContextResponse
    >
{
    public async Task<ProductCategorizationContextResponse> GetContextAsync(
        ProductCategorizationContextRequest request,
        CancellationToken cancellationToken
    )
    {
        var embedding = request.Embedding;
        var title = request.Title ?? "";
        var vendorCategory = request.VendorCategory ?? "";

        // Combine title and vendor category for trigram matching
        var trigramTarget = string.IsNullOrWhiteSpace(vendorCategory)
            ? title
            : $"{title} {vendorCategory}";

        var query = context.Database.SqlQuery<CategoryCandidate>(
            $"""
            WITH RECURSIVE category_hierarchy AS (
                SELECT "Id", "Name", "ParentCategoryId",
                    CAST("Name" AS TEXT) AS hierarchy_path
                FROM "Categories"
                WHERE "ParentCategoryId" IS NULL

                UNION ALL

                SELECT c."Id", c."Name", c."ParentCategoryId",
                    ch.hierarchy_path || ' > ' || CAST(c."Name" AS TEXT)
                FROM "Categories" c
                INNER JOIN category_hierarchy ch ON c."ParentCategoryId" = ch."Id"
            ),
            semantic AS (
                SELECT "Id",
                    ROW_NUMBER() OVER (ORDER BY "Embedding" <=> {embedding}) as rank_semantic
                FROM "Categories"
                ORDER BY "Embedding" <=> {embedding}
                LIMIT 50
            ),
            name_match AS (
                SELECT "Id",
                    ROW_NUMBER() OVER (ORDER BY similarity("Name", {trigramTarget}) DESC) as rank_name
                FROM "Categories"
                WHERE "Name" IS NOT NULL
                ORDER BY similarity("Name", {trigramTarget}) DESC
                LIMIT 50
            ),
            all_ids AS (
                SELECT "Id" FROM semantic
                UNION
                SELECT "Id" FROM name_match
            )
            SELECT
                a."Id" AS "CategoryId",
                COALESCE(CAST(ch."Name" AS VARCHAR), '') AS "Name",
                COALESCE(ch.hierarchy_path, '') AS "HierarchyPath",
                (COALESCE(1.5 / (60 + s.rank_semantic), 0) +
                    COALESCE(1.0 / (60 + n.rank_name), 0)) AS "Rank"
            FROM all_ids a
            INNER JOIN category_hierarchy ch ON a."Id" = ch."Id"
            LEFT JOIN semantic s ON a."Id" = s."Id"
            LEFT JOIN name_match n ON a."Id" = n."Id"
            ORDER BY "Rank" DESC
            LIMIT 15
            """
        );

        var candidates = await query.ToListAsync(cancellationToken);

        return new(candidates);
    }
}
