using System.Text.Json;
using Microsoft.Extensions.AI;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.AI.VendorProductMatching;

namespace ProductAggregator.Infrastructure.AI.Prompts;

public class MatchVendorProductPrompt : IPrompt<VendorProductMatchRequest>
{
    public IEnumerable<ChatMessage> BuildMessages(VendorProductMatchRequest request)
    {
        yield return new ChatMessage(
            ChatRole.System,
            "You are a precision data matching engine. Your task is to identify if any CANDIDATE product is an exact match for the TARGET product. You must make quick decisions and NEVER use thinking mode"
        );

        var userContent = $"""
            # STRICT RULES
            1. A "REALLY CLOSE" match requires the Title, Description and anyother similar fields to align.
            2. If no candidate is close enough match for the TARGET, you must return exactly: "ProductId": null.
            3. YOU MUST MAKE QUICK DECISIONS AND NEVER USE THINKING MODE. If you are not sure, it's better to return "ProductId": null than to make a wrong match.

            ## CANDIDATES:

            {string.Join(
                Environment.NewLine,
                request.VendorProductContext.Candidates.Select(c => JsonSerializer.Serialize(new
                {
                    c.VendorId,
                    c.ProductId,
                    c.Title,
                    c.Description,
                    c.BaseAmount,
                    c.MeasurementUnit,
                    c.MeasurementAmount,
                    c.Rank,
                    c.RawSemanticDistance,
                    c.RawTitleScore,
                    c.RawDescriptionScore,
                    c.Fat,
                    c.SaturatedFat,
                    c.Carbohydrates,
                    c.Sugars,
                    c.Fiber,
                    c.Proteins,
                    c.Salt,
                    c.Sodium,
                    c.Alcohol,
                    c.Calories,
                }))
            )}

            ## TARGET:

            {JsonSerializer.Serialize(request.Target)}
            """;

        yield return new ChatMessage(ChatRole.User, userContent);

        yield return new ChatMessage(
            ChatRole.User,
            "This is the manual code matching score which is calculated based on semantic distance, title similarity, nutrition comparison and image comparison. Here is the score: "
                + request.ManualMatchScore
        );
    }
}
