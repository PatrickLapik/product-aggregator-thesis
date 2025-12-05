using ProductAggregator.Domain.VendorAggregate;
using Vogen;

namespace ProductAggregator.Infrastructure.Data;

[EfCoreConverter<VendorId>]
[EfCoreConverter<VendorName>]
internal partial class VogenEfCoreConverters;