using ProductAggregator.Application.Events.VendorProducts.VendorProductMatchNotFoundViaSku;
using ProductAggregator.Application.Events.VendorProducts.VendorProductRecieved;
using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Common;
using ProductAggregator.Domain.Entities.ProductAggregate;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;
using ProductAggregator.Test.Extensions;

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

        _fixture = new Fixture().Customize(new AutoMoqCustomization { ConfigureMembers = true });

        _fixture.Customize<PriceModel>(x => x.With(y => y.PriceMulitplier, 1m));
    }

    [Fact]
    public async Task AddIntegrationEventWhen_VendorProductIsNotFoundBySkuAsync()
    {
        var uowMock = _fixture.Freeze<Mock<IUnitOfWork>>();
        var vendorProductRepoMock = _fixture.Freeze<Mock<IVendorProductRepository>>();

        vendorProductRepoMock
            .Setup(r => r.GetBySkuAsync(It.IsAny<Text>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((VendorProduct?)null);

        var command = _fixture.Create<VendorProductRecievedEvent>();

        var sut = _fixture.Create<VendorProductRecievedHandler>();

        await sut.Handle(command, TestContext.Current.CancellationToken);

        uowMock.VerifyIntegrationEventPublished<VendorProductMatchNotFoundViaSkuEvent>();
    }

    [Fact]
    public async Task FindVendorProductBySkyAnd_NotUpdatePriceWhen_IncomingPriceIsNotChanged()
    {
        var vendorProductRepoMock = _fixture.Freeze<Mock<IVendorProductRepository>>();
        var priceRepoMock = _fixture.Freeze<Mock<IPriceRepository>>();

        var vendorProduct = _vendorProductBuilder.Build();
        var currentPrice = _priceBuilder.Build();

        var commandPrice = _fixture
            .Build<PriceModel>()
            .With(x => x.Amount, currentPrice.BaseAmount.Value)
            .With(x => x.PriceMulitplier, currentPrice.DiscountMultiplier.Value)
            .With(x => x.PriceType, currentPrice.PriceType)
            .Create();

        var commandVendorProduct = _fixture
            .Build<VendorProductModel>()
            .With(x => x.Price, commandPrice)
            .Create();

        var commandWithIncomingPrice = _fixture
            .Build<VendorProductRecievedEvent>()
            .With(x => x.VendorProduct, commandVendorProduct)
            .Create();

        vendorProductRepoMock
            .Setup(r => r.GetBySkuAsync(It.IsAny<Text>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(vendorProduct);

        priceRepoMock
            .Setup(r =>
                r.GetCurrentPriceAsync(
                    It.IsAny<VendorId>(),
                    It.IsAny<ProductId>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(currentPrice);

        var sut = _fixture.Create<VendorProductRecievedHandler>();

        await sut.Handle(commandWithIncomingPrice, TestContext.Current.CancellationToken);

        Assert.Null(currentPrice.ValidTo);
    }

    [Fact]
    public async Task FindVendorProductBySkyAnd_UpdatePriceWhen_IncomingPriceIsNew()
    {
        var vendorProductRepoMock = _fixture.Freeze<Mock<IVendorProductRepository>>();
        var priceRepoMock = _fixture.Freeze<Mock<IPriceRepository>>();

        var vendorProduct = _vendorProductBuilder.Build();
        var currentPrice = _priceBuilder.Build();

        var command = _fixture.Create<VendorProductRecievedEvent>();

        vendorProductRepoMock
            .Setup(r => r.GetBySkuAsync(It.IsAny<Text>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(vendorProduct);

        priceRepoMock
            .Setup(r =>
                r.GetCurrentPriceAsync(
                    It.IsAny<VendorId>(),
                    It.IsAny<ProductId>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(currentPrice);

        var sut = _fixture.Create<VendorProductRecievedHandler>();

        await sut.Handle(command, TestContext.Current.CancellationToken);

        Assert.NotNull(currentPrice.ValidTo);
    }
}
