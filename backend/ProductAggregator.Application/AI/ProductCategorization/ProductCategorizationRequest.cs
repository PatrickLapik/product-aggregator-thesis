namespace ProductAggregator.Application.AI.ProductCategorization;

public record ProductCategorizationTarget(string Title, string Description, string VendorCategory);

public record ProductCategorizationRequest(
    ProductCategorizationTarget Target,
    ProductCategorizationContextResponse Context
);
