namespace GedBanque.Infrastructure.Messaging.RabbitMq.Consumers;

public interface IRabbitMqMessageHandler
{
    string QueueName { get; }
    Task HandleAsync(ReadOnlyMemory<byte> body, IReadOnlyDictionary<string, object?> headers, CancellationToken ct);
}
