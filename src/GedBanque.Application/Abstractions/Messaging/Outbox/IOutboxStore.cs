namespace GedBanque.Application.Abstractions.Messaging.Outbox;

public interface IOutboxStore
{
    Task EnqueueAsync(OutboxEnqueueRequest request, CancellationToken ct);

    Task<IReadOnlyList<OutboxMessageDto>> GetDueAsync(int take, CancellationToken ct);

    Task<bool> TryMarkProcessingAsync(Guid id, CancellationToken ct);

    Task MarkDoneAsync(Guid id, CancellationToken ct);

    Task MarkFailedOrRetryAsync(Guid id, string error, TimeSpan? retryDelay, CancellationToken ct);
}
