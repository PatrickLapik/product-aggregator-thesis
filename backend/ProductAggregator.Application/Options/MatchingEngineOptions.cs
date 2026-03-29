namespace ProductAggregator.Application.Options;

public class MatchingEngineOptions
{
    public decimal AiTakeoverScoreThreshold { get; set; } = 0.3m;
    public decimal MatchAcceptanceScoreThreshold { get; set; } = 0.8m;
    public decimal ImageComparisonScoreWeight { get; set; } = 0.2m;
    public decimal NutritionComparisonScoreWeight { get; set; } = 0.2m;
    public decimal SemanticDistanceScoreWeight { get; set; } = 0.3m;
    public decimal TitleSimilarityScoreWeight { get; set; } = 0.3m;
    public decimal UnitAmountComparisonScoreWeight { get; set; } = 0.2m;
}
