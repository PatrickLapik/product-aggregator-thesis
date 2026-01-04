using Pgvector;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Application.Features.VendorProducts.Commands.Create.AI;

public record VendorProductModelWithEmbedding(
    VendorId VendorId,
    VendorProductModel Model,
    Vector Embedding
);