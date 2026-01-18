namespace ProductAggregator.Infrastructure.BackgroundServices;

public record VendorProductRecieved(
    string Sku,
    string Title,
    string ImageUrl,
    string PriceHtml,
    string DetailsHtml
);
