using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.Extensions;

public static class ProdcutMediaModelExtension
{
    public static Media ToMediaAggregate(
        this ProductMediaModel model,
        ProductId productId,
        long? size = null
    )
    {
        return new(
            MediaId.From(Guid.NewGuid()),
            Text.From(model.ToMediaKey(productId)),
            Text.From(model.ExtractFileName()),
            size == null ? null : MediaSize.From((long)size)
        );
    }

    public static string ExtractFileName(this ProductMediaModel model)
    {
        var fileName = Path.GetFileName(new Uri(model.Url).LocalPath);

        return fileName;
    }

    public static string ToMediaKey(this ProductMediaModel model, ProductId productId)
    {
        if (model is null)
            return string.Empty;

        return $"product/{productId}/{model.ExtractFileName()}";
    }
}
