namespace ProductAggregator.Infrastructure.BackgroundServices;

public record VendorProductRecieved(
    string Sku,
    string Url,
    string Title,
    string ImageUrl,
    string PriceHtml,
    string DetailsHtml
);
