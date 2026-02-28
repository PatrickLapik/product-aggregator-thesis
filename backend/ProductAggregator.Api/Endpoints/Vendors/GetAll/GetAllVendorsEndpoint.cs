using System.ComponentModel;
using FastEndpoints;
using MediatR;
using ProductAggregator.Api.Endpoints.Common.Enums;
using ProductAggregator.Application.Features.Vendors.Queries.GetAll;

namespace ProductAggregator.Api.Endpoints.Vendors.GetAll;

[DisplayName("Vendor")]
public class GetAllVendorsResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string WebsiteUrl { get; init; } = null!;
    public string LogoUrl { get; init; } = null!;
}

public class GetAllVendors(IMediator mediator) : EndpointWithoutRequest<List<GetAllVendorsResponse>>
{
    private readonly IMediator _mediator = mediator;

    public override void Configure()
    {
        Get(EndpointPath.Vendors);
        AllowAnonymous();
        Options(s =>
        {
            s.WithName("GetAllVendors")
                .WithSummary("Get all vendors")
                .WithDescription("Returns a list of all available vendors.");
            s.WithDescription("Returns a list of all available vendors.");
        });
        ResponseCache(60);
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var vendors = await _mediator.Send(new GetAllVendorsRequest(), ct);

        var response = GetAllVendorsResponseMapper.ToResponse(vendors);

        await Send.OkAsync(response, cancellation: ct);
    }
}

public static class GetAllVendorsResponseMapper
{
    public static List<GetAllVendorsResponse> ToResponse(List<VendorDto>? dto)
    {
        return dto?.Select(v => new GetAllVendorsResponse
                {
                    Id = v.Id,
                    Name = v.Name,
                    WebsiteUrl = v.WebsiteUrl,
                    LogoUrl = v.LogoUrl,
                })
                .ToList()
            ?? [];
    }
}
