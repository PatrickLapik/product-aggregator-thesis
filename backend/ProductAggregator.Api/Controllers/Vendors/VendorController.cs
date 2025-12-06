using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductAggregator.Api.Dtos.Vendors.Requests;
using ProductAggregator.Api.Dtos.Vendors.Responses;
using ProductAggregator.Application.Features.Vendors.Commands.Create;

namespace ProductAggregator.Api.Controllers.Vendors;

public class VendorController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVendorRequest request)
    {
        var vendorId = await mediator.Send(new CreateVendorCommand(request.Name, request.WebsiteUrl));

        return Ok(new CreateVendorResponse(vendorId.Value));
    }
}