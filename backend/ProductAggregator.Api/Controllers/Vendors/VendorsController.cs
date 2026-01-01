using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductAggregator.Api.Dtos.Common;
using ProductAggregator.Api.Dtos.Vendors.Requests;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Application.Features.Vendors.Commands.Create;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Api.Controllers.Vendors;

public class VendorsController(IMediator mediator, IUnitOfWork uow) : ApiControllerBase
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
            Guid.Parse("cac06c6e-3b66-4c17-bbab-ad7f06b60563"),
            new CreateVendorProductModel
            {
                Url = "https://example.com/apple-gaia",
                Sku = "mulonmunn",
                Title = "Apple Gaia, kg",
                Description = "Crunchy red delicous apple",
                Product = new ProductModel
                {
                    Ean = "4742870010944"   
                },
                Price = new PriceModel
                {
                    Amount = 1m,
                    PriceMulitplier = 1m,
                    Type = PriceType.Regular,
                },
            });

        await mediator.Send(command);

        return Ok(); 
    }
    
    [HttpGet("price")]
    public async Task<IActionResult> PriceChanged()
    {
        var price = new Price(
            PriceId.From(Guid.NewGuid()),
            VendorId.From(Guid.NewGuid()),
            ProductId.From(Guid.NewGuid()),
            PriceAmount.From(10m),
            PriceMultiplier.From(1m),
            PriceType.Regular,
            DateTime.UtcNow
        ); 

        price.Expire();
        
        await uow.SaveChangesAsync();
        
        return Ok();
    }
}