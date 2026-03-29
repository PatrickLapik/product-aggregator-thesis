using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Pgvector;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.Abstractions.Services;
using ProductAggregator.Application.AI.VendorProductMatching;
using ProductAggregator.Application.Events.VendorProducts;
using ProductAggregator.Application.Events.VendorProducts.VendorProductMatchNotFoundViaEan;
using ProductAggregator.Application.Exceptions;
using ProductAggregator.Application.Extensions;
using ProductAggregator.Application.Options;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;

namespace ProductAggregator.Application.Services;

public class VendorProductMatchingService(
    IPrompt<VendorProductMatchRequest> promptBuilder,
    IChatClient chatClient,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    IContextProviderService<
        VendorProductContextRequest,
        VendorProductContextResponse
    > contextProviderService,
    IImageComparisonService imageComparisonService,
    IOptions<R2Options> r2Options,
    IOptions<MatchingEngineOptions> matchingEngineOptions,
    IMeasurementUnitRepository measurementUnitRepository,
    IMemoryCache memoryCache,
    ILogger<VendorProductMatchingService> logger
) : IVendorProductMatchingService
{
    private Vector? VendorProductEmbedding { get; set; }
    private readonly string R2ObjBaseUrl = r2Options.Value.ObjectAccessBaseUrl;
    private readonly IMemoryCache _memoryCache = memoryCache;
    private readonly ILogger<VendorProductMatchingService> _logger = logger;
    private readonly MatchingEngineOptions _matchingEngineOptions = matchingEngineOptions.Value;

    public async Task<ProductId?> FindMatchAsync(
        VendorProductMatchNotFoundViaEanEvent notification,
        CancellationToken cancellationToken
    )
    {
        var embedding = await GetVendorProductEmbeddingAsync(notification, cancellationToken);

        var candidates = await contextProviderService.GetContextAsync(
            new VendorProductContextRequest(notification.VendorId, notification.Model, embedding),
            cancellationToken
        );

        MatchResult result = await FindPossibleMatchViaMatchingEngine(notification, candidates);

        if (result.ProductId.HasValue)
        {
            _logger.LogInformation(
                "Vendor product {VendorProductSku} matched with product {ProductId} with score {Score}",
                notification.Model.Sku,
                result.ProductId.Value,
                result.Score
            );
            return result.ProductId;
        }

        if (
            result.Score > _matchingEngineOptions.AiTakeoverScoreThreshold
            && result.FilteredCandidates is not null
        )
        {
            var aiResult = await FindPossibleMatchViaLLM(
                notification,
                result.FilteredCandidates,
                cancellationToken
            );

            if (aiResult.HasValue)
            {
                _logger.LogInformation(
                    "Vendor product {VendorProductSku} matched via LLM with product {ProductId} with score {Score}",
                    notification.Model.Sku,
                    aiResult.Value,
                    result.Score
                );
                return aiResult.Value;
            }
        }

        _logger.LogInformation(
            "Vendor product {VendorProductSku} has no good match. Best score was {Score}",
            notification.Model.Sku,
            result.Score
        );

        return null;
    }

    public async Task<Vector> GetVendorProductEmbeddingAsync(
        VendorProductMatchNotFoundViaEanEvent notification,
        CancellationToken cancellationToken
    )
    {
        if (VendorProductEmbedding is not null)
        {
            return VendorProductEmbedding;
        }

        var generatedEmbedding = await embeddingGenerator.GenerateAsync(
            notification.Model.ToEmbeddingFormat(),
            cancellationToken: cancellationToken
        );

        var embedding = generatedEmbedding.ToPgVector();

        VendorProductEmbedding = embedding;

        return embedding;
    }

    private async Task<MatchResult> FindPossibleMatchViaMatchingEngine(
        VendorProductMatchNotFoundViaEanEvent target,
        VendorProductContextResponse candidates
    )
    {
        var filteredCandidates = candidates
            .Candidates.Where(c =>
                c.RawTitleScore > 0.3m
                || c.RawDescriptionScore > 0.3m
                || c.RawSemanticDistance > 0.6m
            )
            .ToList();

        if (filteredCandidates.Count == 0)
            return new MatchResult(null, 0m);

        var scoredCandidates = new List<ScoredCandidate>();

        string? groupedImageKey = null;

        for (var i = 0; i < filteredCandidates.Count; i++)
        {
            var candidate = filteredCandidates[i];

            if (i % 3 == 0)
                groupedImageKey = candidate.ImageKey;

            var score = await CalculateMatchScore(target, candidate, groupedImageKey);
            scoredCandidates.Add(new ScoredCandidate(candidate, score));
        }

        var bestMatch = scoredCandidates.OrderByDescending(c => c.Score).FirstOrDefault();

        if (bestMatch is null)
            return new MatchResult(null, 0m);

        if (bestMatch.Score > _matchingEngineOptions.MatchAcceptanceScoreThreshold)
            return new MatchResult(ProductId.From(bestMatch.Candidate.ProductId), bestMatch.Score);

        return new MatchResult(
            null,
            bestMatch.Score,
            new VendorProductContextResponse(filteredCandidates)
        );
    }

    private async Task<decimal> CalculateMatchScore(
        VendorProductMatchNotFoundViaEanEvent target,
        VendorProductContext candidate,
        string? imageKeyOverride = null
    )
    {
        var targetProduct = target.Model.Product;

        var signals = new List<(decimal score, decimal weight)>
        {
            (candidate.RawSemanticDistance, _matchingEngineOptions.SemanticDistanceScoreWeight),
            (candidate.RawTitleScore, _matchingEngineOptions.TitleSimilarityScoreWeight),
        };

        if (targetProduct.UnitAmount.Amount is not null && candidate.MeasurementAmount is not null)
        {
            var targetUnit = await GetMeasurementUnitAsync(
                Unit.From(targetProduct.UnitAmount.MeasurementUnit)
            );

            var targetAmount = targetProduct.UnitAmount.Amount * targetUnit?.ConversionFactor.Value;

            if (
                targetAmount.HasValue
                && Math.Abs(targetAmount.Value - (decimal)candidate.MeasurementAmount.Value)
                    <= 0.01m
            )
            {
                signals.Add((1m, _matchingEngineOptions.UnitAmountComparisonScoreWeight));
            }
            else
            {
                signals.Add((0m, _matchingEngineOptions.UnitAmountComparisonScoreWeight));
            }
        }

        if (targetProduct.Nutrition is not null)
        {
            var nutritionScore = CompareNutritionInfo(targetProduct.Nutrition, candidate);
            if (nutritionScore > 0m)
                signals.Add(
                    (nutritionScore, _matchingEngineOptions.NutritionComparisonScoreWeight)
                );
        }

        var imageKey = imageKeyOverride ?? candidate.ImageKey;

        if (targetProduct.Media?.Url is not null && imageKey is not null)
        {
            var candidateImageUrl = $"{R2ObjBaseUrl}/{imageKey}";
            var imgScore = await imageComparisonService.ByPhashAndColorSim(
                targetProduct.Media.Url,
                candidateImageUrl
            );

            if (imgScore is not null)
                signals.Add(((decimal)imgScore, _matchingEngineOptions.ImageComparisonScoreWeight));
        }

        var totalWeight = signals.Sum(s => s.weight);
        return totalWeight == 0 ? 0 : signals.Sum(s => s.score * s.weight) / totalWeight;
    }

    private async Task<ProductId?> FindPossibleMatchViaLLM(
        VendorProductMatchNotFoundViaEanEvent notification,
        VendorProductContextResponse candidates,
        CancellationToken cancellationToken
    )
    {
        var promptData = new VendorProductMatchRequest(notification.Model, candidates);

        var prompt = promptBuilder.BuildMessages(promptData);

        var chatOptions = new ChatOptions
        {
            MaxOutputTokens = 8000,
            Reasoning = new ReasoningOptions { Effort = ReasoningEffort.Medium },
        };

        var match = await chatClient.GetResponseAsync<VendorProductMatchResponse>(
            prompt,
            chatOptions,
            cancellationToken: cancellationToken
        );

        return match.Result.ProductId.HasValue
            ? ProductId.From(match.Result.ProductId.Value)
            : null;
    }

    private static decimal CompareNutritionInfo(
        ProductNutritionModel target,
        VendorProductContext candidate
    )
    {
        var fields = new[]
        {
            GetFieldScore((decimal?)target.Calories, (decimal?)candidate.Calories, tolerance: 5),
            GetFieldScore((decimal?)target.Fat, (decimal?)candidate.Fat, tolerance: 2),
            GetFieldScore(
                (decimal?)target.SaturatedFat,
                (decimal?)candidate.SaturatedFat,
                tolerance: 1
            ),
            GetFieldScore(
                (decimal?)target.Carbohydrates,
                (decimal?)candidate.Carbohydrates,
                tolerance: 2
            ),
            GetFieldScore((decimal?)target.Sugars, (decimal?)candidate.Sugars, tolerance: 2),
            GetFieldScore((decimal?)target.Proteins, (decimal?)candidate.Proteins, tolerance: 2),
            GetFieldScore((decimal?)target.Fiber, (decimal?)candidate.Fiber, tolerance: 2),
            GetFieldScore((decimal?)target.Salt, (decimal?)candidate.Salt, tolerance: 0.5m),
        };

        var compared = fields.Where(f => f.HasValue).ToList();
        if (compared.Count == 0)
            return 0m;

        return compared.Average(f => f!.Value);
    }

    private static decimal? GetFieldScore(decimal? target, decimal? candidate, decimal tolerance)
    {
        if (!target.HasValue || !candidate.HasValue)
            return null;
        var diff = Math.Abs(target.Value - candidate.Value);
        return Math.Max(0, 1 - (diff / (tolerance * 2)));
    }

    private async Task<MeasurementUnit> GetMeasurementUnitAsync(Unit key)
    {
        var cacheKey = $"MeasurementUnit_{key.Value}";

        if (!_memoryCache.TryGetValue(cacheKey, out MeasurementUnit? measurementUnit))
        {
            measurementUnit =
                await measurementUnitRepository.GetByUnitAsync(key)
                ?? throw new BusinessRuleException(
                    $"Measurement unit not found for key: {key.Value}"
                );

            _memoryCache.Set(cacheKey, measurementUnit, TimeSpan.FromDays(7));

            return measurementUnit;
        }

        return measurementUnit
            ?? throw new BusinessRuleException(
                $"Measurement unit not found in cache for key: {key.Value}"
            );
    }
}

public record ScoredCandidate(VendorProductContext Candidate, decimal Score);

public record MatchResult(
    ProductId? ProductId,
    decimal Score,
    VendorProductContextResponse? FilteredCandidates = null
);
