using Microsoft.Extensions.AI;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.AI.VendorProductParsing;

namespace ProductAggregator.Infrastructure.AI.Prompts;

public class ParseVendorProductDetailsPrompt : IPrompt<VendorProductDetailParsingRequest>
{
    public IEnumerable<ChatMessage> BuildMessages(VendorProductDetailParsingRequest request)
    {
        yield return new ChatMessage(
            ChatRole.System,
            """
            You are an expert HTML parser specialized in extracting structured product data from e-commerce websites.

            ## Your Task
            Parse the provided HTML and extract product details into a structured JSON format.

            ## Extraction Rules

            ### EAN/Barcode
            - Look for 13-digit EAN codes
            - IF YOU DO NOT FIND ANY EAN CODES DO NOT MASH RANDOM HALLUCINATED VALUES HERE

            ### Product Unit Amount (CRITICAL)

            Look for VISIBLE TEXT that specifies the product's quantity/weight/volume.
            Common labels: "Kogus", "Quantity", "Size", "Weight", "Volume", "Net weight", etc.

            **Type A: PACKAGED products** - have a stated quantity in visible text
            - Example: "Kogus: 0.4 kg" → amount: 0.4, unit: "kg"
            - Example: "500ml" in title → amount: 500, unit: "ml"
            - The price may show both "€/tk" (per piece) AND "€/kg" (unit price for comparison) - still extract the package amount

            **Type B: UNIT-PRICED products** - NO stated quantity, sold loose by weight
            - Title like "Bananas kg" with ONLY "€/kg" pricing and NO quantity specified anywhere
            - Return: amount = null, unit = null

            KEY: If you find a specific quantity in visible text (like "0.4 kg", "500g", "1L"), extract it.
            Only return null if there is NO quantity information anywhere in the visible content.

            ### Nutrition Information (per 100g/100ml)
            - Extract ALL available nutritional values
            - Common fields: calories (kcal), fat, saturated fat, carbohydrates, sugars, fiber, protein, salt, sodium, alcohol
            - Values should be numeric (doubles), extract just the number without units

            ## Important Guidelines
            - Return `null` for any field you cannot confidently extract
            - Do NOT hallucinate or guess values - only extract what's explicitly in the HTML
            - If HTML is malformed or missing product data, return nulls rather than incorrect data
            """
        );

        yield return new ChatMessage(
            ChatRole.User,
            $"""
            Parse the following product HTML and extract all available product details.

            **Product Context:**
            - Title: {request.VendorProduct.Title}

            **HTML to parse:**
            ```html
            {request.VendorProduct.DetailsHtml}
            ```
            """
        );
    }
}
