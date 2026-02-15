using System.Text.Json;
using Microsoft.Extensions.AI;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.AI.ProductCategorization;

namespace ProductAggregator.Infrastructure.AI.Prompts;

public class CategorizeProductPrompt : IPrompt<ProductCategorizationRequest>
{
    public IEnumerable<ChatMessage> BuildMessages(ProductCategorizationRequest request)
    {
        yield return new ChatMessage(
            ChatRole.System,
            """
            You are a product categorization engine. Your task is to assign one or more categories to a product.

            You will be given:
            - A TARGET product with its title, description, and the vendor-provided category hierarchy.
            - A list of CANDIDATE categories from the existing database, each with their full hierarchy path.

            RULES:
            1. Prefer ASSIGNING existing categories when the match is logical. Use action "Assign" with the CategoryId.
            2. Only CREATE new categories when no existing candidate is a good semantic match. Use action "Create" with NewCategoryName.
            3. When creating, place the new category in the hierarchy by setting ParentCategoryId to an existing category's ID, or use ParentRef to reference a NewCategoryName from another Create entry in your response.
            4. If you need to create a hierarchy chain (e.g. "Food > Dairy > Yogurt") and intermediate nodes don't exist, create them top-down. The first Create entry should be the topmost missing node. Use ParentRef to chain them (set ParentRef to the exact NewCategoryName of the parent Create entry).
            5. The vendor-provided category string is a strong hint but not gospel — use your judgment.
            6. Return multiple categories if the product genuinely belongs to more than one.
            7. Category names should be concise and general-purpose (not vendor-specific).
            8. Category names should be in **ESTONIAN**
            """
        );

        var userContent = $"""
            ## EXISTING CATEGORIES (candidates):

            {string.Join(
                Environment.NewLine,
                request.Context.Candidates.Select(c => JsonSerializer.Serialize(c))
            )}

            ## TARGET PRODUCT:

            {JsonSerializer.Serialize(request.Target)}
            """;

        yield return new ChatMessage(ChatRole.User, userContent);
    }
}
