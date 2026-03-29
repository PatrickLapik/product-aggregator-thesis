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
            "You are a precision data matching engine. Your task is to identify if any CANDIDATE product is an exact match for the TARGET product"
        );

        var userContent = $"""
            # STRICT RULES
            1. A "REALLY CLOSE" match requires the Title, Description and anyother similar fields to align.
            2. If no candidate is close enough match for the TARGET, you must return exactly: "ProductId": null.
            3. Null values between TARGET and CANDIDATE fields are to be ignored in the comparison, and should not count as mismatches.
            4. Multiple candidates may share the same ProductId they are the same product sold by different vendors. Return the shared ProductId if any 
               of them match.

            ## CANDIDATES:

            {string.Join(
                Environment.NewLine,
                request.VendorProductContext.Candidates.Select(c => JsonSerializer.Serialize(new
                {
                    c.VendorId,
                    c.ProductId,
                    c.Title,
                    c.Description,
                    c.MeasurementUnit,
                    c.MeasurementAmount,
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

            {
                JsonSerializer.Serialize(new
                {
                    request.Target.Title,
                    request.Target.Description,
                    request.Target.Product.UnitAmount.MeasurementUnit,
                    request.Target.Product.UnitAmount.Amount,
                    request.Target.Product.Nutrition?.Fat,
                    request.Target.Product.Nutrition?.SaturatedFat,
                    request.Target.Product.Nutrition?.Carbohydrates,
                    request.Target.Product.Nutrition?.Sugars,
                    request.Target.Product.Nutrition?.Fiber,
                    request.Target.Product.Nutrition?.Proteins,
                    request.Target.Product.Nutrition?.Salt,
                    request.Target.Product.Nutrition?.Sodium,
                    request.Target.Product.Nutrition?.Alcohol,
                    request.Target.Product.Nutrition?.Calories,
                })
            }
            """;

        yield return new ChatMessage(ChatRole.User, userContent);
    }
}
