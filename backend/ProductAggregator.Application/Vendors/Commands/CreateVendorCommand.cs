namespace ProductAggregator.Application.Vendors.Commands;

public record CreateVendorCommand(
    string Name,
    string WebsiteUrl
);
