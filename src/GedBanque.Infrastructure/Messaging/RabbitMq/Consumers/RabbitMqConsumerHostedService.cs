using GedBanque.Infrastructure.Messaging.RabbitMq.Connections;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace GedBanque.Infrastructure.Messaging.RabbitMq.Consumers;


public sealed class RabbitMqConsumerHostedService : BackgroundService
{
    private readonly IRabbitMqConnectionProvider _connProvider;
    private readonly IEnumerable<IRabbitMqMessageHandler> _handlers;
    private readonly ILogger<RabbitMqConsumerHostedService> _logger;

    public RabbitMqConsumerHostedService(
        IRabbitMqConnectionProvider connProvider,
        IEnumerable<IRabbitMqMessageHandler> handlers,
        ILogger<RabbitMqConsumerHostedService> logger)
    {
        _connProvider = connProvider;
        _handlers = handlers;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var conn = await _connProvider.GetOpenConnectionAsync(stoppingToken);
        await using var channel = await conn.CreateChannelAsync(cancellationToken: stoppingToken);

        foreach (var h in _handlers)
        {
            await channel.QueueDeclareAsync(
                queue: h.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (_, ea) =>
            {
                try
                {
                    var headers = (IReadOnlyDictionary<string, object?>?)ea.BasicProperties?.Headers
                                  ?? new Dictionary<string, object?>();

                    await h.HandleAsync(ea.Body, headers, stoppingToken);
                    await channel.BasicAckAsync(ea.DeliveryTag, multiple: false, cancellationToken: stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Consumer error queue={Queue}", h.QueueName);
                    await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true, cancellationToken: stoppingToken);
                }
            };

            await channel.BasicConsumeAsync(
                queue: h.QueueName,
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken);

            _logger.LogInformation("RabbitMQ consuming queue={Queue}", h.QueueName);
        }

        // keep alive
        while (!stoppingToken.IsCancellationRequested)
            await Task.Delay(1000, stoppingToken);
    }
}
