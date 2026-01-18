using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Test.Extensions;

public static class UnitOfWorkMockExtensions
{
    public static void VerifyIntegrationEventPublished<T>(this Mock<IUnitOfWork> mock)
        where T : IApplicationEvent
    {
        mock.Verify(u => u.AddApplicationEvent(It.IsAny<T>()), Times.Once);
    }
}
