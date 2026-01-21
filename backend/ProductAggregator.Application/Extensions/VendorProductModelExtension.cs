using Pgvector;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;

namespace ProductAggregator.Application.Extensions;

public static class VendorProductModelExtension
{
    public static string ToEmbeddingFormat(this VendorProductModel model)
    {
        if (model == null)
            return string.Empty;

        var origin = model.Product?.Meta?.Origin;

        return $"Product: {model.Title}" + string.Empty + origin != null
            ? $"Origin: {origin}"
            : string.Empty + $"Description: {model.Description}";
    }

    public static VendorProduct ToVendorProductAggregate(
        this VendorProductModel model,
        VendorId vendorId,
        ProductId productId,
        Vector embedding
    )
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
