using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Application.Events.VendorProducts.VendorProductRecieved;

public record VendorProductRecievedEvent(
    Guid? VendorId,
    string Sku,
    string Url,
    string Title,
    string ImageUrl,
    string PriceHtml,
    string DetailsHtml
) : IApplicationEvent;
