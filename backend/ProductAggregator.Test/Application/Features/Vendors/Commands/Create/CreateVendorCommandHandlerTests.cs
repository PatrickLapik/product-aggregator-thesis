using Moq;
using ProductAggregator.Application.Features.Vendors.Commands.Create;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.VendorAggregate;

namespace ProductAggregator.Test.Application.Features.Vendors.Commands.Create;

public class CreateVendorCommandHandlerShould
{
    [Fact]
    public async Task CreateVendorAndReturnIdWithValidCommand()
    {
        var repo = new Mock<IVendorRepository>();
        var uow = new Mock<IUnitOfWork>();
        var expectedId = VendorId.From(Guid.NewGuid());

        repo.Setup(r => r.CreateAsync(It.IsAny<Vendor>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedId);
        
        var command = new VendorCommandBuilder().Build();

        var handler = new CreateVendorHandler(repo.Object, uow.Object);

        var result = await handler.Handle(command, default);

        Assert.Equal(expectedId, result);
        repo.Verify(r => r.CreateAsync(It.Is<Vendor>(v => v.Name == command.Name), It.IsAny<CancellationToken>()), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        uow.Verify(u => u.TrackAggregate(It.Is<Vendor>(v => v.Name == command.Name)), Times.Once);
    }

    [Fact]
    public async Task ThrowWhenInvalidCommand()
    {
        var repo = new Mock<IVendorRepository>();
        var uow = new Mock<IUnitOfWork>();

        var command = new VendorCommandBuilder()
            .WithName("   ")
            .Build();

        var handler = new CreateVendorHandler(repo.Object, uow.Object);

        await Assert.ThrowsAsync<ValueObjectValidationException>
        (async () => await handler.Handle(command, default));

        repo.Verify(r => r.CreateAsync(It.IsAny<Vendor>(), It.IsAny<CancellationToken>()), Times.Never);
        uow.Verify(u => u.SaveChangesAsync(), Times.Never);
    }
}