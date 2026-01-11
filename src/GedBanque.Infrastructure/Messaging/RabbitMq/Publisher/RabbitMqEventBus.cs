using GedBanque.Application.Abstractions.Messaging.EventBus;
using GedBanque.Infrastructure.Messaging.RabbitMq.Connections;
using GedBanque.Infrastructure.Options.RabbitMq;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace GedBanque.Infrastructure.Messaging.RabbitMq.Publisher;

public sealed class RabbitMqEventBus : IEventBus
{
    private readonly IRabbitMqConnectionProvider _connProvider;
    private readonly RabbitMqOptions _opt;
    private readonly ILogger<RabbitMqEventBus> _logger;

    public RabbitMqEventBus(
        IRabbitMqConnectionProvider connProvider,
        IOptions<RabbitMqOptions> options,
        ILogger<RabbitMqEventBus> logger)
    {
        _connProvider = connProvider;
        _opt = options.Value;
        _logger = logger;
    }

    public async Task PublishAsync(string messageType, string payloadJson, string? headersJson, CancellationToken ct)
    {
        if (!_opt.Enabled) return;

        if (string.IsNullOrWhiteSpace(messageType))
            throw new ArgumentException("messageType is required.", nameof(messageType));

        var conn = await _connProvider.GetOpenConnectionAsync(ct);
        await using var channel = await conn.CreateChannelAsync(cancellationToken: ct);

        await channel.ExchangeDeclareAsync(
            exchange: _opt.ExchangeName,
            type: _opt.ExchangeType,
            durable: _opt.ExchangeDurable,
            autoDelete: false,
            arguments: null,
            cancellationToken: ct);

        var routingKey = string.IsNullOrWhiteSpace(_opt.RoutingKeyPrefix)
            ? messageType
            : $"{_opt.RoutingKeyPrefix}.{messageType}";

        var props = new BasicProperties
        {
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent,
            Type = messageType,
            Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds())
        };

        if (!string.IsNullOrWhiteSpace(headersJson))
        {
            try
            {
                using var doc = JsonDocument.Parse(headersJson);
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                    foreach (var p in doc.RootElement.EnumerateObject())
                        dict[p.Name] = p.Value.ValueKind == JsonValueKind.String ? p.Value.GetString() : p.Value.ToString();

                    props.Headers = dict; 
                }
            }
            catch { /* ignore */ }
        }

        var body = Encoding.UTF8.GetBytes(string.IsNullOrWhiteSpace(payloadJson) ? "{}" : payloadJson);

        await channel.BasicPublishAsync(
            exchange: _opt.ExchangeName,
            routingKey: routingKey,
            mandatory: false,
            basicProperties: props,
            body: body,
            cancellationToken: ct);

        _logger.LogDebug("RabbitMQ published type={Type} rk={RK}", messageType, routingKey);
    }
}
