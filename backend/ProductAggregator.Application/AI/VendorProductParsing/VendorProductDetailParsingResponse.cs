using ProductAggregator.Application.Events.VendorProducts;

namespace ProductAggregator.Application.AI.VendorProductParsing;

public record VendorProductDetailParsingResponse(
    ProductMetaModel ProductMetaModel,
    ProductNutritionModel NutritionModel,
    ProductUnitAmountModel ProductUnitAmountModel,
    string Description
);
