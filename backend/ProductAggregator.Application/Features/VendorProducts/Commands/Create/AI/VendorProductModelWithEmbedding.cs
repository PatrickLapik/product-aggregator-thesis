using Pgvector;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;

public record CreateVendorProductModelWithEmbedding(
    CreateVendorProductModel Model,
    Vector Embedding
);