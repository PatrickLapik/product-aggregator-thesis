using Moq;
using ProductAggregator.Application.Features.Vendors.Commands.Create;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Test.Builders;
using Vogen;

namespace ProductAggregator.Test.Application.Commands;

public class CreateVendorCommandHandlerShould
{
    [Fact]
    public async Task CreateVendorWithValidCommand()
    {
        var repo = new Mock<IVendorRepository>();
        var expectedId = VendorId.From(Guid.NewGuid());

        repo.Setup(r => r.CreateAsync(It.IsAny<Vendor>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedId);

        var command = new VendorCommandBuilder().Build();

        var handler = new CreateVendorHandler(repo.Object);

        var result = await handler.Handle(command, default);

        Assert.Equal(expectedId, result);
        repo.Verify(r => r.CreateAsync(It.IsAny<Vendor>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ThrowWhenInvalidCommand()
    {
        var repo = new Mock<IVendorRepository>();

        repo.Setup(r => r.CreateAsync(It.IsAny<Vendor>(), It.IsAny<CancellationToken>()));

        var command = new VendorCommandBuilder()
            .WithName("   ")
            .Build();

        var handler = new CreateVendorHandler(repo.Object);

        await Assert.ThrowsAsync<ValueObjectValidationException>
            (async () => await handler.Handle(command, default));
        repo.Verify(r => r.CreateAsync(It.IsAny<Vendor>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}