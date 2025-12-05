using ProductAggregator.Domain.VendorAggregate;
using ProductAggregator.Domain.Common;
using Vogen;

namespace ProductAggregator.Infrastructure.Data;

[EfCoreConverter<VendorId>]
[EfCoreConverter<VendorName>]
[EfCoreConverter<Url>]
internal partial class VogenEfCoreConverters;