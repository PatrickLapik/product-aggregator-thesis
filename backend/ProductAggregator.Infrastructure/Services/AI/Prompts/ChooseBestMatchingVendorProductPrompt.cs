using System.Text.Json;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;
using ProductAggregator.Application.Abstractions.AI;

namespace ProductAggregator.Infrastructure.Services.AI.Prompts;

public class ChooseBestMatchingVendorProductPrompt : IPrompt<VendorProductMatchRequest>
{
    public string SystemInstructions { get; } = "You are a product matching expert, you have to find a single best match for the TARGET product from a list of CANDITATE products!";
    
    public string BuildUserPrompt(VendorProductMatchRequest data)
    {
        var prompt = "Here are the CANDITATE products: \n"; 
        
        var similarProducts = string
            .Join("\n", data.Canditates.Select(c => JsonSerializer.Serialize(c)));
        
        prompt += similarProducts + '\n';
        
        prompt += "Here is the TARGET product you have to match to those CANDIDATE prodcuts: \n";
        
        prompt += JsonSerializer.Serialize(data.Target);
        
        return prompt;
    }
}