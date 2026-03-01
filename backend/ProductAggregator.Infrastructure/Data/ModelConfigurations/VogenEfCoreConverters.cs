using Microsoft.VisualBasic;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.CategoryAggregate;
using ProductAggregator.Domain.Entities.MeasurementUnitAggregate;
using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.ShoppingCartItemAggregate;
using ProductAggregator.Domain.Entities.UnitAmountAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using Vogen;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

[EfCoreConverter<CategoryId>]
[EfCoreConverter<ProductNutritionId>]
[EfCoreConverter<MediaId>]
[EfCoreConverter<PriceId>]
[EfCoreConverter<ProductId>]
[EfCoreConverter<VendorId>]
[EfCoreConverter<Url>]
[EfCoreConverter<CategoryName>]
[EfCoreConverter<NutrientAmount>]
[EfCoreConverter<Ean>]
[EfCoreConverter<VendorName>]
[EfCoreConverter<Text>]
[EfCoreConverter<PriceBaseAmount>]
[EfCoreConverter<UnitPrice>]
[EfCoreConverter<PriceMultiplier>]
[EfCoreConverter<MediaSize>]
[EfCoreConverter<MeasurementUnitId>]
[EfCoreConverter<Unit>]
[EfCoreConverter<BaseUnit>]
[EfCoreConverter<ConversionFactor>]
[EfCoreConverter<UnitAmountId>]
[EfCoreConverter<UnitAmountValue>]
[EfCoreConverter<ShoppingCartId>]
[EfCoreConverter<Quantity>]
[EfCoreConverter<ShoppingCartItemId>]
internal partial class VogenEfCoreConverters;
