using RabbitMQ.Client;

namespace GedBanque.Infrastructure.Messaging.RabbitMq.Connections;

public interface IRabbitMqConnectionProvider : IAsyncDisposable
{
    Task<IConnection> GetOpenConnectionAsync(CancellationToken ct);
}
