using Pgvector;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;
using ProductAggregator.Domain.Entities.VolumeAggregate;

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
    
    public static VendorProduct ToVendorProductAggregate(this CreateVendorProductModel model, VendorId vendorId, ProductId productId, Vector embedding)
    {
        var (title, description) = (model?.Title, model?.Description);

        return new(
            vendorId,
            productId,
            Url.From(model!.Url),
            embedding,
            Text.From(model.Sku),
            title == null ? null : Text.From(title),
            description == null ? null : Text.From(description)
        );
    }
}