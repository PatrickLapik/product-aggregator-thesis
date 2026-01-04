using ProductAggregator.Domain.Abstractions;

namespace ProductAggregator.Test.Extensions;

public static class UnitOfWorkMockExtensions
{
    public static void VerifyIntegrationEventPublished<T>(this Mock<IUnitOfWork> mock)
        where T : IIntegrationEvent
    {
        mock.Verify(u => u.AddIntegrationEvent(It.IsAny<T>()), Times.Once); 
    }
}