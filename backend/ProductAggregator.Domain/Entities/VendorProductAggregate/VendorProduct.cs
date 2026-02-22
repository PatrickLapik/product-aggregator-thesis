using Pgvector;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Domain.Entities.VendorProductAggregate;

public class VendorProduct : AggregateRoot
{
    private VendorProduct() { }

    public VendorProduct(
        VendorId vendorId,
        ProductId productId,
        Url url,
        Vector embedding,
        Text? sku = null,
        Text? title = null,
        Text? description = null
    )
    {
        VendorId = vendorId;
        ProductId = productId;
        Url = url;
        Embedding = embedding;
        Sku = sku;
        Title = title;
        Description = description;
    }

    public VendorId VendorId { get; private set; }
    public ProductId ProductId { get; private set; }
    public Url Url { get; private set; }
    public Vector Embedding { get; private set; } = null!;
    public Text? Sku { get; private set; }
    public Text? Title { get; private set; }
    public Text? Description { get; private set; }
    
    public VendorProduct UpdateMissingData(VendorProduct? incoming)
    {
        if (incoming is null)
            return this;

        Sku ??= incoming.Sku;
        Title ??= incoming.Title;
        Description ??= incoming.Description;

        return this;
    }
}
