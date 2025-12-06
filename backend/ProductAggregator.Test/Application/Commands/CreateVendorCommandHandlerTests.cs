using Moq;
using ProductAggregator.Application.Vendors.Commands;
using ProductAggregator.Domain.VendorAggregate;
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

        repo.Setup(r => r.CreateAsync(It.IsAny<Vendor>()))
            .ReturnsAsync(expectedId);

        var command = new VendorCommandBuilder().Build();

        var handler = new CreateVendorCommandHandler(repo.Object);

        var result = await handler.Handle(command);

        Assert.Equal(expectedId, result);
        repo.Verify(r => r.CreateAsync(It.IsAny<Vendor>()), Times.Once);
    }

    [Fact]
    public async Task ThrowWhenInvalidCommand()
    {
        var repo = new Mock<IVendorRepository>();

        repo.Setup(r => r.CreateAsync(It.IsAny<Vendor>()));

        var command = new VendorCommandBuilder()
            .WithName("   ")
            .Build();

        var handler = new CreateVendorCommandHandler(repo.Object);

        await Assert.ThrowsAsync<ValueObjectValidationException>
            (async () => await handler.Handle(command));
        repo.Verify(r => r.CreateAsync(It.IsAny<Vendor>()), Times.Never);
    }
}