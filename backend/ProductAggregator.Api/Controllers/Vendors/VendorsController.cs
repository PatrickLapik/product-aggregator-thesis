using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductAggregator.Api.Dtos.Common;
using ProductAggregator.Api.Dtos.Vendors.Requests;
using ProductAggregator.Application.Features.Vendors.Commands.Create;
using ProductAggregator.Domain.Abstractions.AI;
using ProductAggregator.Infrastructure.Services.AI.Prompts;

namespace ProductAggregator.Api.Controllers.Vendors;

public class VendorsController(IMediator mediator, IEmbeddingService embed) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVendorRequest request)
    {
        var vendorId = await mediator.Send(new CreateVendorCommand(request.Name, request.WebsiteUrl));

        return Ok(new CommonCreateResponse(vendorId.Value));
    }
    
    [HttpGet("hello")]
    public async Task<IActionResult> Embed()
    {
        var embedding = await embed.GenerateEmbeddingAsync("Hello world!");
        
        return Ok(embedding);
    }
}