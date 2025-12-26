using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductAggregator.Api.Dtos.Common;
using ProductAggregator.Api.Dtos.Vendors.Requests;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Application.Features.Vendors.Commands.Create;

namespace ProductAggregator.Api.Controllers.Vendors;

public class VendorsController(IMediator mediator) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVendorRequest request)
    {
        var vendorId = await mediator.Send(new CreateVendorCommand(request.Name, request.WebsiteUrl));

        return Ok(new CommonCreateResponse(vendorId.Value));
    }
    
    [HttpGet]
    public async Task<IActionResult> Test()
    {
        var command = new CreateVendorProductCommand(
            Guid.NewGuid(),
            new CreateVendorProductModel
            {
                Url = "https://example.com/apple-gaia",
                Sku = "selver-sdf2",
                Title = "Apple Gaia, kg",
                Description = "Crunchy red delicous apple",
                Product = new ProductModel
                {
                    Volume = new ProductVolumeModel
                    {
                        Amount = 100,
                        Unit = "ml"
                    }
                }
            });

        await mediator.Send(command);

        return Ok(); 
    }
}