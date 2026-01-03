using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Application.IntegrationEvents.VendorProduct;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.PriceAggregate;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;

namespace ProductAggregator.Test.Application.Features.VendorProducts.Commands.Create;

public class CreateVendorProductCommandHandlerShould
{
    private readonly PriceBuilder _priceBuilder;
    private readonly VendorProductBuilder _vendorProductBuilder;
    private readonly IFixture _fixture;
    public CreateVendorProductCommandHandlerShould()
    {
        _priceBuilder = new PriceBuilder();
        
        _vendorProductBuilder = new VendorProductBuilder();

        _fixture = new Fixture()
            .Customize(new AutoMoqCustomization
            {
                ConfigureMembers = true  
            });
        
        _fixture.Customize<PriceModel>(x => x.With(y => y.PriceMulitplier, 1m));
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
        
        await sut.Handle(command, TestContext.Current.CancellationToken);
        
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
        
        var vendorProduct = _vendorProductBuilder.Build();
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
        
        await sut.Handle(commandWithIncomingPrice, TestContext.Current.CancellationToken);
        
        Assert.Null(currentPrice.ValidTo);
    }
    
    [Fact]
    public async Task FindVendorProductBySkyAnd_UpdatePriceWhen_IncomingPriceIsNew()
    {
        var uowMock = _fixture.Freeze<Mock<IUnitOfWork>>();
        var vendorProductRepoMock = _fixture.Freeze<Mock<IVendorProductRepository>>();
        var priceRepoMock = _fixture.Freeze<Mock<IPriceRepository>>();
        
        var vendorProduct = _vendorProductBuilder.Build();
        var currentPrice = _priceBuilder.Build();
        
        var command = _fixture.Create<CreateVendorProductCommand>();

        vendorProductRepoMock
            .Setup(r => r.GetBySkuAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(vendorProduct);
        
        priceRepoMock
            .Setup(r => r.GetCurrentPriceAsync(It.IsAny<VendorId>(), It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(currentPrice);
        
        var sut = _fixture.Create<CreateVendorProductHandler>();
        
        await sut.Handle(command, TestContext.Current.CancellationToken);
        
        priceRepoMock.Verify(r =>
            r.CreateAsync(It.IsAny<Price>(), It.IsAny<CancellationToken>()),
            Times.Once
        );
        
        Assert.NotNull(currentPrice.ValidTo);
    }
}