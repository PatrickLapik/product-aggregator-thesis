using Microsoft.VisualBasic;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VolumeAggregate;
using ProductAggregator.Infrastructure.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace ProductAggregator.Infrastructure.Mappers;

[Mapper]
public partial class ProductMapper
{
    public partial Product ToAggregate(ProductEF ef);
    public partial ProductEF ToEF(Product aggregate);
    private static ProductId MapProductId(Guid id) => ProductId.From(id);
    private static Ean MapEAN(string ean) => Ean.From(ean);
}