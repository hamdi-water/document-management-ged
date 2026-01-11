namespace GedBanque.Application.Abstractions.Messaging.EventBus;

public interface IEventBus
{
    Task PublishAsync(string messageType, string payloadJson, string? headersJson, CancellationToken ct);
}
