using ProductAggregator.Application.Features.VendorProducts.Commands.Create;

namespace ProductAggregator.Application.AI.VendorProductParsing;

public record VendorProductDetailParsingResponse(
    ProductVolumeModel ProductVolumeModel,
    ProductMetaModel ProductMetaModel,
    ProductNutritionModel NutritionModel,
    string Description
);
