using System.Text;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProductAggregator.Infrastructure.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ProductAggregator.Infrastructure.BackgroundServices;

public class ScrapedVendorProductConsumerBackgroundService(IOptions<RabbitMQOptions> settings, ILogger<ScrapedVendorProductConsumerBackgroundService> logger) : BackgroundService
{
    private readonly RabbitMQOptions _settings = settings.Value;
    private readonly ILogger<ScrapedVendorProductConsumerBackgroundService> _logger = logger;

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _settings.Host,
            Port = _settings.Port,
            UserName = _settings.User,
            Password = _settings.Password
        };

        using var connection = await factory.CreateConnectionAsync(cancellationToken);
        using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await channel.ExchangeDeclareAsync(
            exchange: _settings.Exchange,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false,
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            queue: _settings.Queue,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            queue: _settings.Queue,
            exchange: _settings.Exchange,
            routingKey: _settings.ProductRoutingKey,
            cancellationToken: cancellationToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            try
            {
                
            }
            catch (Exception)
            {
                
            }

            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            _logger.LogInformation("[X] Recieved message: {}", message);
            await channel.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: cancellationToken);
        };

        await channel.BasicConsumeAsync(_settings.Queue, autoAck: false, consumer: consumer, cancellationToken: cancellationToken);
    }
}