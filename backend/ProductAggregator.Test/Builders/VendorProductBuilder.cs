using Pgvector;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;

namespace ProductAggregator.Test.Builders;

public class VendorProductBuilder
{
    VendorId VendorId = VendorId.From(Guid.NewGuid());
    ProductId ProductId = ProductId.From(Guid.NewGuid());
    Url Url = Url.From("https://example.com/product");
    Vector Embedding = new(v);
    Text? Sku = Text.From("SKU-123");
    Text? Title = Text.From("Sample Product Title");
    Text? Description = Text.From("Sample Product Description");
    private static readonly float[] v = [0.1f, 0.2f, 0.3f];

    public VendorProductBuilder WithVendorId(Guid vendorId)
    {
        VendorId = VendorId.From(vendorId);
        return this;
    }

    public VendorProductBuilder WithProductId(Guid productId)
    {
        ProductId = ProductId.From(productId);
        return this;
    }

    public VendorProductBuilder WithUrl(string url)
    {
        Url = Url.From(url);
        return this;
    }

    public VendorProductBuilder WithEmbedding(float[] embedding)
    {
        Embedding = new Vector(embedding);
        return this;
    }

    public VendorProductBuilder WithSku(string? sku)
    {
        Sku = sku is null ? null : Text.From(sku);
        return this;
    }

    public VendorProductBuilder WithTitle(string? title)
    {
        Title = title is null ? null : Text.From(title);
        return this;
    }

    public VendorProductBuilder WithDescription(string? description)
    {
        Description = description is null ? null : Text.From(description);
        return this;
    }

    public VendorProduct Build()
    {
        return new VendorProduct(
            VendorId,
            ProductId,
            Url,
            Embedding,
            Sku,
            Title,
            Description
        );
    }
}
