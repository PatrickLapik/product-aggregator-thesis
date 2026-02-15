namespace ProductAggregator.Application.AI.ProductCategorization;

public record CategoryCandidate(Guid CategoryId, string Name, string HierarchyPath, double Rank);

public record ProductCategorizationContextResponse(List<CategoryCandidate> Candidates);
