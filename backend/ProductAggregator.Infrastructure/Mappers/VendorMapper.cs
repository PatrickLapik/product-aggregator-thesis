using System;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Infrastructure.Data.Models;
using Riok.Mapperly.Abstractions;

namespace ProductAggregator.Application.Mappers;

[Mapper]
public partial class VendorMapper
{
    [MapperIgnoreSource(nameof(VendorEF.CreatedAt))]
    [MapperIgnoreSource(nameof(VendorEF.UpdatedAt))]
    public partial Vendor ToAggregate(VendorEF ef);

    [MapperIgnoreTarget(nameof(VendorEF.CreatedAt))]
    [MapperIgnoreTarget(nameof(VendorEF.UpdatedAt))]
    public partial VendorEF ToEF(Vendor aggregate);

    private static VendorId MapVendorId(Guid id) => VendorId.From(id);

    private static VendorName MapVendorName(string name) => VendorName.From(name);

    private static Url MapWebsiteUrl(string websiteUrl) => Url.From(websiteUrl);
}