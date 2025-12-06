namespace ProductAggregator.Api.Dtos.Vendors.Requests;
public record CreateVendorRequest(
    string Name,
    string WebsiteUrl
);