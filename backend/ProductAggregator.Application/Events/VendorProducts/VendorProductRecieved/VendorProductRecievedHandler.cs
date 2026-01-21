using MediatR;
using Microsoft.Extensions.AI;
using ProductAggregator.Application.Abstractions.AI;
using ProductAggregator.Application.AI.VendorProductParsing;
using ProductAggregator.Application.Events.VendorProducts.VendorProductCreated;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Application.Events.VendorProducts.VendorProductRecieved;

public class VendorProductRecievedHandler(
    IPrompt<VendorProductDetailParsingRequest> productDetailPrompt,
    IPrompt<VendorProductPriceParsingRequest> productPricePrompt,
    IChatClient chatClient,
    IUnitOfWork uow
) : INotificationHandler<VendorProductRecievedEvent>
{
    public async Task Handle(
        VendorProductRecievedEvent notification,
        CancellationToken cancellationToken
    )
    {
        var builtDetailPrompt = productDetailPrompt.BuildMessages(
            new VendorProductDetailParsingRequest(notification)
        );

        var detailsResponse =
            await chatClient.GetResponseAsync<VendorProductDetailParsingResponse>(
                builtDetailPrompt,
                cancellationToken: cancellationToken
            )
            ?? throw new InvalidOperationException(
                "Details response not recieved while processing request"
            );

        var builtPricePrompt = productPricePrompt.BuildMessages(
            new VendorProductPriceParsingRequest(notification)
        );

        var priceResponse =
            await chatClient.GetResponseAsync<VendorProductPriceParsingResponse>(
                builtPricePrompt,
                cancellationToken: cancellationToken
            )
            ?? throw new InvalidOperationException(
                "Price response not recieved while processing request"
            );

        var priceMultiplier = priceResponse.Result.Price / priceResponse.Result.FullPrice;

        var priceModel = new PriceModel
        {
            PriceMulitplier = priceMultiplier,
            Amount = priceResponse.Result.FullPrice,
            UnitPrice = priceResponse.Result.FullUnitPrice,
            PriceType = priceResponse.Result.PriceType,
        };

        var response = detailsResponse.Result;

        var productModel = new ProductModel
        {
            Media = new ProductMediaModel { Url = notification.ImageUrl },
            Meta = response.ProductMetaModel,
            Nutrition = response.NutritionModel,
            UnitAmount = response.ProductUnitAmountModel,
        };

        var vendorProductModel = new VendorProductModel
        {
            Price = priceModel,
            Product = productModel,
            Title = notification.Title,
            Sku = notification.Sku,
            Url = notification.Url,
            Description = detailsResponse.Result.Description,
        };

        uow.AddApplicationEvent(
            new VendorProductCreatedEvent(notification.VendorId ?? Guid.Empty, vendorProductModel)
        );

        await uow.SaveChangesAsync(cancellationToken);
    }
}
