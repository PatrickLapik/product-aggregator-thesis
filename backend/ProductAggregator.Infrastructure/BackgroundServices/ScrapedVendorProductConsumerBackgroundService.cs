using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProductAggregator.Application.Events.VendorProducts.VendorProductRecieved;
using ProductAggregator.Domain.Abstractions;
using ProductAggregator.Infrastructure.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ProductAggregator.Infrastructure.BackgroundServices;

public class ScrapedVendorProductConsumerBackgroundService(
    IOptions<RabbitMQOptions> settings,
    IServiceScopeFactory serviceScopeFactory,
    ILogger<ScrapedVendorProductConsumerBackgroundService> logger
) : BackgroundService
{
    private readonly RabbitMQOptions _settings = settings.Value;
    private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;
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
            exchange: _settings.Exchange,
            routingKey: _settings.ProductRoutingKey,
            cancellationToken: cancellationToken
        );

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            try
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var scopedUow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

                var message =
                    JsonSerializer.Deserialize<VendorProductRecievedEvent>(ea.Body.Span, _jsonOpts)
                    ?? throw new InvalidOperationException(
                        $"Failed to parse consumed message: {ea.ConsumerTag}"
                    );

                scopedUow.AddApplicationEvent(message);

                await scopedUow.SaveChangesAsync(cancellationToken);

                await channel.BasicAckAsync(
                    ea.DeliveryTag,
                    multiple: false,
                    cancellationToken: cancellationToken
                );
            }
            catch (Exception)
            {
                await channel.BasicNackAsync(
                    ea.DeliveryTag,
                    multiple: false,
                    requeue: false,
                    cancellationToken: cancellationToken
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
}
