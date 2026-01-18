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

            ### Product Volume/Weight
            - Extract the amount and unit separately (e.g., "500ml" → amount: 500, unit: "ml", "500g" → amount: 500, unit: "g")
            - DO NOT NORMALIZE THE UNITS
            - Look in: title, description, specifications table, product attributes

            ### Nutrition Information (per 100g/100ml)
            - Extract ALL available nutritional values
            - Common fields: calories (kcal), fat, saturated fat, carbohydrates, sugars, fiber, protein, salt, sodium, alcohol
            - Values should be numeric (doubles), extract just the number without units

            ## Important Guidelines
            - Return `null` for any field you cannot confidently extract
            - Do NOT hallucinate or guess values - only extract what's explicitly in the HTML
            - If HTML is malformed or missing product data, return nulls rather than incorrect data
            - Numbers should be parsed as actual numbers, not strings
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

            Extract and return the product details as JSON.
            """
        );
    }
}
