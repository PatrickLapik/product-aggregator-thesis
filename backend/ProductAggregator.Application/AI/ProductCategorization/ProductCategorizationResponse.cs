using System.Text.Json.Serialization;

namespace ProductAggregator.Application.AI.ProductCategorization;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CategorizationAction
{
    Assign,
    Create,
}

public record CategoryAssignment(
    CategorizationAction Action,
    Guid? CategoryId,
    string? NewCategoryName,
    Guid? ParentCategoryId,
    string? ParentRef,
    string Reasoning
);

public record ProductCategorizationResponse(List<CategoryAssignment> Categories);
