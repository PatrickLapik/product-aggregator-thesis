using Pgvector;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;

public record VendorProductModelWithEmbedding(
    VendorProductModel Model,
    Vector Embedding
);