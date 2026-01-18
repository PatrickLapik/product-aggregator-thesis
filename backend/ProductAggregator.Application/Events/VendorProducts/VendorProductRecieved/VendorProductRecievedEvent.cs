using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Application.Events.VendorProducts.VendorProductRecieved;

public record VendorProductRecievedEvent(
    string Sku,
    string Title, 
    string ImageUrl,
    string PriceHtml,
    string DetailsHtml 
) : IApplicationEvent;