using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Infrastructure.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace ProductAggregator.Infrastructure.Mappers;

[Mapper]
public partial class VendorMapper
{
    [MapperIgnoreSource(nameof(VendorEF.VendorProducts))]
    public partial Vendor ToAggregate(VendorEF ef);

    [MapperIgnoreTarget(nameof(VendorEF.VendorProducts))]
    public partial VendorEF ToEF(Vendor aggregate);

    private static VendorId MapVendorId(Guid id) => VendorId.From(id);

    private static VendorName MapVendorName(string name) => VendorName.From(name);

    private static Url MapWebsiteUrl(string websiteUrl) => Url.From(websiteUrl);
}