using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.CategoryAggregate;
using ProductAggregator.Domain.Entities.MediaAggregate;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using Vogen;

namespace ProductAggregator.Infrastructure.Data.ModelConfigurations;

[EfCoreConverter<CategoryId>]
[EfCoreConverter<ProductNutritionId>]
[EfCoreConverter<ProductVolumeId>]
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
[EfCoreConverter<VolumeAmount>]
[EfCoreConverter<VolumeUnit>]
[EfCoreConverter<PriceAmount>]
[EfCoreConverter<PriceMultiplier>]
[EfCoreConverter<MediaSize>]
internal partial class VogenEfCoreConverters;
