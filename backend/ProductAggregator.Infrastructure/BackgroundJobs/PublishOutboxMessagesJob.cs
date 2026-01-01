using System.Reflection;
using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductAggregator.Domain.Abstractions;
using Quartz;

namespace ProductAggregator.Infrastructure.BackgroundJobs;

public class PublishOutboxMessagesJob(
    AppDbContext dbContext,
    IUnitOfWork uow,
    IPublisher publisher
) : IJob
{
    private readonly AppDbContext _db = dbContext;
    private readonly IPublisher _publisher = publisher;
    private readonly int MessagesBatchCount = 10;
    
    private static readonly Assembly ApplicationAssembly = typeof(Application.DependencyInjection).Assembly;

    public async Task Execute(IJobExecutionContext context)
    {
        var messages = await _db.OutboxMessages
            .Where(m => m.ProcessedOn == null)
            .Take(MessagesBatchCount)
            .ToListAsync();
        
        foreach (var m in messages)
        {
            try
            {
                var messageType = ApplicationAssembly.GetType(m.Type) ?? throw new InvalidOperationException($"Message Type {m.Type} possibly Not From this Project");
                var deserializedMessage = JsonSerializer.Deserialize(m.Content, messageType) ?? throw new InvalidOperationException("Failed to deserialize message content");
                
                await _publisher.Publish(deserializedMessage); 
                
                m.ProcessedOn = DateTime.UtcNow;
                
                _db.OutboxMessages.Update(m);
            } 
            catch (Exception ex)
            {
                m.Error = ex.Message;
                m.ProcessedOn = DateTime.UtcNow;
                _db.OutboxMessages.Update(m);
            }
        }
        
        await uow.SaveChangesAsync();
    }
}