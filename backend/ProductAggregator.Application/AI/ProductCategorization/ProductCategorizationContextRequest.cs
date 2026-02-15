using Pgvector;

namespace ProductAggregator.Application.AI.ProductCategorization;

public record ProductCategorizationContextRequest(
    string Title,
    string Description,
    string VendorCategory,
    Vector Embedding
);
