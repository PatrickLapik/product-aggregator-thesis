using ProductAggregator.Domain.Entities.VendorProductAggregate;
using ProductAggregator.Infrastructure.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace ProductAggregator.Infrastructure.Mappers;

[Mapper]
public partial class VendorProductMapper 
{
    [MapperIgnoreSource(nameof(VendorProductEF.Product))]
    [MapperIgnoreSource(nameof(VendorProductEF.Vendor))]
    [MapperIgnoreSource(nameof(VendorProductEF.Embedding))]
    public partial VendorProduct ToAggregate(VendorProductEF ef);

    [MapperIgnoreTarget(nameof(VendorProductEF.Product))]
    [MapperIgnoreTarget(nameof(VendorProductEF.Vendor))]
    [MapperIgnoreTarget(nameof(VendorProductEF.Embedding))]
    public partial VendorProductEF ToEF(VendorProduct aggregate);

}