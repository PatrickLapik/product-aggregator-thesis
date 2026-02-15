using System.Text.Json;
using System.Text.Json.Serialization;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProductAggregator.Application.Events.VendorProducts.VendorProductRecieved;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Domain.Abstractions.Repositories;
using ProductAggregator.Domain.Entities.VendorAggregate;
using ProductAggregator.Infrastructure.Data;
using ProductAggregator.Infrastructure.Extensions;
using ProductAggregator.Infrastructure.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ProductAggregator.Infrastructure.BackgroundServices;

public class ScrapedVendorProductConsumerBackgroundService(
    IOptions<RabbitMQOptions> settings,
    IServiceScopeFactory serviceScopeFactory,
    IMemoryCache cache,
    ILogger<ScrapedVendorProductConsumerBackgroundService> logger
) : BackgroundService
{
    private readonly RabbitMQOptions _settings = settings.Value;
    private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;
    private readonly IMemoryCache _cache = cache;
    private readonly ILogger<ScrapedVendorProductConsumerBackgroundService> _logger = logger;
    private static readonly JsonSerializerOptions _jsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _settings.Host,
            Port = _settings.Port,
            UserName = _settings.User,
            Password = _settings.Password,
        };

        using var connection = await factory.CreateConnectionAsync(cancellationToken);
        using var channel = await connection.CreateChannelAsync(
            cancellationToken: cancellationToken
        );

        await channel.ExchangeDeclareAsync(
            exchange: _settings.Exchange,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken
        );

        await channel.QueueDeclareAsync(
            queue: _settings.Queue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken
        );

        await channel.QueueBindAsync(
            queue: _settings.Queue,
            routingKey: _settings.QueueBindRoutingKey,
            exchange: _settings.Exchange,
            cancellationToken: cancellationToken
        );

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            try
            {
                using var scope = _serviceScopeFactory.CreateScope();

                var scopedDb = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var scopedPublisher = scope.ServiceProvider.GetRequiredService<IPublisher>();
                var scopedUow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                var message =
                    JsonSerializer.Deserialize<VendorProductRecieved>(ea.Body.Span, _jsonOpts)
                    ?? throw new InvalidOperationException(
                        $"Failed to parse consumed message: {ea.ConsumerTag}"
                    );

                var vendorName = ExtractVendorName(ea.RoutingKey);

                var vendorId =
                    await GetVendorIdAsync(vendorName, cancellationToken)
                    ?? throw new InvalidOperationException("Couldn't find specified vendor");

                await scopedPublisher.Publish(message.ToVendorProductRecievedEvent(vendorId));

                await scopedUow.SaveChangesAsync(cancellationToken);

                await channel.BasicAckAsync(
                    ea.DeliveryTag,
                    multiple: false,
                    cancellationToken: cancellationToken
                );

                _logger.LogInformation("Consumed message from {}", ea.RoutingKey);
            }
            catch (Exception ex)
            {
                await channel.BasicNackAsync(
                    ea.DeliveryTag,
                    multiple: false,
                    requeue: false,
                    cancellationToken: cancellationToken
                );

                _logger.LogError(
                    "Failed to consume message from {} \n Further details {}",
                    ea.RoutingKey,
                    ex.Message
                );
            }
        };

        await channel.BasicConsumeAsync(
            _settings.Queue,
            autoAck: false,
            consumer: consumer,
            cancellationToken: cancellationToken
        );

        await Task.Delay(Timeout.Infinite, cancellationToken);
    }

    private async Task<Guid?> GetVendorIdAsync(
        string vendorName,
        CancellationToken cancellationToken
    )
    {
        if (_cache.TryGetValue(vendorName, out Guid cachedId))
            return cachedId;

        using var scope = _serviceScopeFactory.CreateScope();
        var scopedVendorRepo = scope.ServiceProvider.GetRequiredService<IVendorRepository>();
        var vendor = await scopedVendorRepo.GetByName(
            VendorName.From(vendorName),
            cancellationToken
        );

        if (vendor is null)
            return null;

        _cache.Set(
            vendorName,
            vendor.Id.Value,
            new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
                SlidingExpiration = TimeSpan.FromMinutes(15),
            }
        );

        return vendor.Id.Value;
    }

    private static string ExtractVendorName(string routingKey)
    {
        var splitKey = routingKey.Split('.');

        if (splitKey.Length >= 3)
            return splitKey[1];

        return "";
    }
}
