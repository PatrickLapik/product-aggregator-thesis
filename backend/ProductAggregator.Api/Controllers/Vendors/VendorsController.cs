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
        // #Todo make context provider not include vendor products in comparison which already have a product

        var command = new CreateVendorProductCommand(
            Guid.Parse("6f5dfbf2-7c99-4b7b-b4dd-977c375a7295"),
            new VendorProductModel
            {
                Url = "https://example.com/strawberry-juicy",
                Sku = "meganosk",
                Title = "Good strawberry, kg",
                Description = "Juicy red delicous strawberry",
                Product = new ProductModel
                {
                    Media = new ProductMediaModel
                    {
                        Url = "https://static.vecteezy.com/system/resources/thumbnails/057/068/323/small/single-fresh-red-strawberry-on-table-green-background-food-fruit-sweet-macro-juicy-plant-image-photo.jpg" 
                    },
                    Volume = new ProductVolumeModel
                    {
                        Amount = 2,
                        Unit = "KG"
                    }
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