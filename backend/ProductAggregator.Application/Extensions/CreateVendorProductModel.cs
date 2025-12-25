using ProductAggregator.Application.Features.VendorProducts.Commands.Create;

namespace ProductAggregator.Application.Extensions;

public static class CreateVendorProductModelExtension
{
    public static string ToEmbeddingFormat(this CreateVendorProductModel model)
    {
        if (model == null) return String.Empty;
        
        var (amount, unit, origin) = (
            model.Product?.Volume?.Amount,
            model.Product?.Volume?.Unit,
            model.Product?.Meta?.Origin
          );
        
        return 
            $"Product: {model.Title}" +
            amount != null && unit != null ? $"Volume: {amount} {unit}" : String.Empty +
            origin != null ? $"Origin: {origin}" : String.Empty +
            $"Description: {model.Description}"
        ;
    }
}