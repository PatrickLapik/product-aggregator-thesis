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

        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(model.Title))
            parts.Add($"Product: {model.Title}");

        var unitAmount = model.Product?.UnitAmount;
        if (unitAmount?.Amount != null && !string.IsNullOrWhiteSpace(unitAmount.MeasurementUnit))
            parts.Add($"Size: {unitAmount.Amount} {unitAmount.MeasurementUnit}");

        var meta = model.Product?.Meta;
        if (!string.IsNullOrWhiteSpace(meta?.Origin))
            parts.Add($"Origin: {meta.Origin}");

        if (!string.IsNullOrWhiteSpace(model.Description))
            parts.Add($"Description: {model.Description}");

        return string.Join(". ", parts);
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
