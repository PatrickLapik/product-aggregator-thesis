using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Application.IntegrationEvents.VendorProduct;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;
using ProductAggregator.Test.Extensions;

namespace ProductAggregator.Test.Application.Features.VendorProducts.Commands.Create;

public class CreateVendorProductCommandHandlerShould
{
    private readonly PriceBuilder _priceBuilder;
    private readonly IFixture _fixture;
    public CreateVendorProductCommandHandlerShould()
    {
        _priceBuilder = new PriceBuilder();

        _fixture = new Fixture()
            .Customize(new VogenCustomization())
            .Customize(new AutoMoqCustomization
            {
                ConfigureMembers = true  
            });
    }

    [Fact]
    public async Task AddIntegrationEventAndSaveWhen_VendorProductIsNotFoundBySkuAsync()
    {
        var uowMock = _fixture.Freeze<Mock<IUnitOfWork>>();
        var vendorProductRepoMock = _fixture.Freeze<Mock<IVendorProductRepository>>();
        var priceRepoMock = _fixture.Freeze<Mock<IPriceRepository>>();


        vendorProductRepoMock
            .Setup(r => r.GetBySkuAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((VendorProduct?)null);

        var command = _fixture.Create<CreateVendorProductCommand>();
        
        var sut = _fixture.Create<CreateVendorProductHandler>();
        
        await sut.Handle(command, CancellationToken.None);
        
        uowMock.Verify(u =>
            u.AddIntegrationEvent(It.Is<VendorProductMatchNotFoundViaSkuIntegrationEvent>(e =>
                e.VendorId == VendorId.From(command.VendorId)
            )),
            Times.Once
        );
        
        uowMock.Verify(u =>
            u.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once
        );
        
        priceRepoMock.VerifyNoOtherCalls();
    } 
    
    [Fact]
    public async Task FindVendorProductBySkyAnd_NotUpdatePriceWhen_IncomingPriceIsNotChanged()
    {
        var uowMock = _fixture.Freeze<Mock<IUnitOfWork>>();
        var vendorProductRepoMock = _fixture.Freeze<Mock<IVendorProductRepository>>();
        var priceRepoMock = _fixture.Freeze<Mock<IPriceRepository>>();
        
        var vendorProduct = _fixture.Create<VendorProduct>();
        var currentPrice = _priceBuilder.Build();

        var commandPrice = _fixture.Build<PriceModel>()
            .With(x => x.Amount, currentPrice.Amount.Value)
            .With(x => x.PriceMulitplier, currentPrice.PriceMultiplier.Value)
            .With(x => x.Type, currentPrice.Type)
            .Create();
        
        var commandVendorProduct = _fixture.Build<VendorProductModel>()
            .With(x => x.Price, commandPrice)
            .Create();
        
        var commandWithIncomingPrice = _fixture.Build<CreateVendorProductCommand>()
            .With(x => x.VendorProduct, commandVendorProduct)
            .Create();
        
        vendorProductRepoMock
            .Setup(r => r.GetBySkuAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(vendorProduct);
        
        priceRepoMock
            .Setup(r => r.GetCurrentPriceAsync(It.IsAny<VendorId>(), It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(currentPrice);
        
        
        var sut = _fixture.Create<CreateVendorProductHandler>();
        
        await sut.Handle(commandWithIncomingPrice, CancellationToken.None);
        
        uowMock.Verify(u =>
            u.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once
        );
        
        priceRepoMock.Verify(r =>
            r.GetCurrentPriceAsync(It.IsAny<VendorId>(), It.IsAny<ProductId>(), It.IsAny<CancellationToken>()),
            Times.Once
        );
        
        priceRepoMock.Verify(r =>
            r.CreateAsync(It.IsAny<Price>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
        
        vendorProductRepoMock.Verify(r =>
            r.GetBySkuAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Once
        );
            
    }
}