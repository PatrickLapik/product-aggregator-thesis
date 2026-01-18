using System.Text;
using Microsoft.Extensions.AI;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.AI.VendorProductParsing;
using ProductAggregator.Domain.Entities.PriceAggregate;

namespace ProductAggregator.Infrastructure.AI.Prompts;

public class ParseVendorProductPricePrompt : IPrompt<VendorProductPriceParsingRequest>
{
    private static readonly string PriceTypeEnumValues = BuildPriceTypeEnum();

    private static string BuildPriceTypeEnum()
    {
        var sb = new StringBuilder();
        foreach (var value in Enum.GetValues<PriceType>())
        {
            sb.AppendLine($"- **{value}** (value: {(int)value})");
        }
        return sb.ToString().TrimEnd();
    }

    public IEnumerable<ChatMessage> BuildMessages(VendorProductPriceParsingRequest request)
    {
        yield return new ChatMessage(
            ChatRole.System,
            $"""
            You are an expert HTML parser specialized in extracting pricing data from e-commerce websites.

            ## Your Task
            Parse the provided price HTML and extract the current price, original price (if discounted), and determine the price type.

            ## Price Types
            You must classify the price into one of these types:

            {PriceTypeEnumValues}

            **Campaing**: If there is a discount overall
            **Regular**: If there is no discount
            **Member**: If there is a discount for members

            ## Extraction Rules

            ### Amount (Current/Selling Price)
            - Extract the CURRENT price the customer would pay
            - This is the final price after any discounts
            - Parse as a decimal number (e.g., "12.99", "12,99" → 12.99)

            ### Full Amount (Original Price Before Discount)
            - Extract the ORIGINAL price before any discount was applied
            - If there is NO discount, set this to the same value as Amount

            ## Important Guidelines
            - Always return numeric values, not strings
            - If you cannot find a price, return amount: 0
            - discountAmount should be >= amount (it's the higher original price)
            - When no discount exists: discountAmount = amount
            - Do NOT hallucinate prices - only extract what's explicitly shown
            """
        );

        yield return new ChatMessage(
            ChatRole.User,
            $"""
            Parse the following price HTML and extract the pricing information.

            **Product Context:**
            - SKU: {request.VendorProduct.Sku}
            - Title: {request.VendorProduct.Title}

            **Price HTML to parse:**
            ```html
            {request.VendorProduct.PriceHtml}
            ```

            Extract and return the price details as JSON.
            """
        );
    }
}
