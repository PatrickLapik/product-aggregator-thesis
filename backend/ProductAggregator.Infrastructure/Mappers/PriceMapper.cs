using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Infrastructure.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace ProductAggregator.Infrastructure.Mappers;

[Mapper]
public partial class PriceMapper 
{
    [MapperIgnoreSource(nameof(PriceEF.VendorProduct))]
    public partial Price ToAggregate(PriceEF ef);
    [MapperIgnoreTarget(nameof(PriceEF.VendorProduct))]
    public partial PriceEF ToEF(Price aggregate);

}