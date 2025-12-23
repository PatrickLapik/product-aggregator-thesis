using ProductAggregator.Domain.Entities.NutritionAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VolumeAggregate;
using ProductAggregator.Infrastructure.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace ProductAggregator.Infrastructure.Mappers;

[Mapper]
public partial class ProductMapper
{
    [MapperIgnoreSource(nameof(ProductEF.VendorProducts))]
    [MapperIgnoreSource(nameof(ProductEF.Categories))]
    [MapperIgnoreSource(nameof(ProductEF.Media))]
    public partial Product ToAggregate(ProductEF ef);
    public partial ProductEF ToEF(Product aggregate);

    [MapperIgnoreSource(nameof(ProductVolumeEf.Product))]
    public partial ProductVolume ToAggregate(ProductVolumeEf ef);

    [MapperIgnoreTarget(nameof(ProductVolumeEf.Product))]
    public partial ProductVolumeEf ToEF(ProductVolume aggregate);

    [MapperIgnoreSource(nameof(ProductNutritionEf.Product))]
    public partial ProductNutrition ToAggregate(ProductNutritionEf ef);

    [MapperIgnoreTarget(nameof(ProductNutritionEf.Product))]
    public partial ProductNutritionEf ToEF(ProductNutrition aggregate);
    private static ProductId MapProductId(Guid id) => ProductId.From(id);
    private static Ean MapEAN(string ean) => Ean.From(ean);
}