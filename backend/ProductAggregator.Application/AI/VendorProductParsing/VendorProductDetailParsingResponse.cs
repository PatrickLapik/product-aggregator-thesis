using ProductAggregator.Application.Features.VendorProducts.Commands.Create;

namespace ProductAggregator.Application.AI.VendorProductParsing;

public record VendorProductDetailParsingResponse(
    ProductMetaModel ProductMetaModel,
    ProductNutritionModel NutritionModel,
    ProductUnitAmountModel ProductUnitAmountModel,
    string Description
);
