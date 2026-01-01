using ProductAggregator.Application.Features.VendorProducts.Commands.Create;
using ProductAggregator.Application.IntegrationEvents.VendorProduct;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Domain.Entities.VendorProductAggregate;

namespace ProductAggregator.Test.Application.Features.VendorProducts.Commands.Create;

public class CreateVendorProductCommandHandlerShould
{
    [Fact]
    public async Task AddsIntegrationEventAndSavesWhen_VendorProductIsNotFoundBySkuAsync()
    {
        var fixture = CreateFixture(); 
        
        var uowMock = fixture.Freeze<Mock<IUnitOfWork>>();
        var vendorProductRepoMock = fixture.Freeze<Mock<IVendorProductRepository>>();
        var priceRepoMock = fixture.Freeze<Mock<IPriceRepository>>();


        vendorProductRepoMock
            .Setup(r => r.GetBySkuAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((VendorProduct?)null);

        var command = fixture.Create<CreateVendorProductCommand>();
        
        var sut = fixture.Create<CreateVendorProductHandler>();
        
        await sut.Handle(command, CancellationToken.None);
        
        uowMock.Verify(u =>
            u.AddIntegrationEvent(It.Is<VendorProductMatchNotFoundViaSkuIntegrationEvent>(e =>
                e.VendorId == VendorId.From(command.VendorId)
            )),
            Times.Once);
        
        uowMock.Verify(u =>
            u.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
        
        priceRepoMock.VerifyNoOtherCalls();
    } 
    
    private static IFixture CreateFixture()
    {
        return new Fixture()
            .Customize(new AutoMoqCustomization
            {
                ConfigureMembers = true  
            });
    }
}