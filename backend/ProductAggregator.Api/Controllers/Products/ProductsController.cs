using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductAggregator.Api.Dtos.Common;
using ProductAggregator.Api.Dtos.Products.Requests;
using ProductAggregator.Application.Features.Products.Commands.Create;

namespace ProductAggregator.Api.Controllers.Products;

public class ProductsController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest createProductRequest)
    {
        var productId = await mediator.Send(new CreateProductCommand(createProductRequest.Ean)); 
        
        return Ok(new CommonCreateResponse(productId.Value));
    }
}