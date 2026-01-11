using GedBanque.Application.Abstractions.Messaging.Outbox;
using GedBanque.Infrastructure.Messaging.Json;
using GedBanque.Infrastructure.Persistence.DbFirst;
using Microsoft.EntityFrameworkCore;

namespace GedBanque.Infrastructure.Messaging.Outbox.Store;

public sealed class OutboxEfStore : IOutboxStore
{
    private readonly BankGradeDbContext _db;

    public OutboxEfStore(BankGradeDbContext db) => _db = db;

    public async Task EnqueueAsync(OutboxEnqueueRequest request, CancellationToken ct)
    {
        if (request is null) throw new ArgumentNullException(nameof(request));

        if (string.IsNullOrWhiteSpace(request.MessageType))
            throw new ArgumentException("MessageType is required.", nameof(request));

        if (string.IsNullOrWhiteSpace(request.PayloadJson))
            throw new ArgumentException("PayloadJson is required.", nameof(request));

        var occurred = request.OccurredAt ?? DateTimeOffset.UtcNow;
        var available = request.AvailableAt ?? occurred;

        // ✅ store headers as JSON object string
        var headers = JsonDoc.MergeHeaders(request.HeadersJson, request.CorrelationId);

        // ✅ if you want to validate payload json (optional)
        var payload = JsonDoc.EnsureJson(request.PayloadJson);

        var entity = new GedBanque.Infrastructure.Persistence.DbFirst.Entities.OutboxMessage
        {
            Id = Guid.NewGuid(),
            BankId = request.BankId,
            AggregateType = request.AggregateType,
            AggregateId = request.AggregateId,

            MessageType = request.MessageType.Trim(),

            // ✅ entity columns are string (this fixes JsonDocument<->string errors)
            PayloadJson = payload,
            HeadersJson = headers,

            // ✅ entity timestamps scaffolded as DateTime
            OccurredAt = JsonDoc.ToUtcDateTime(occurred),
            AvailableAt = JsonDoc.ToUtcDateTime(available),
            ProcessedAt = null,

            Status = (short)OutboxStatus.Pending,
            Error = null
        };

        _db.OutboxMessages.Add(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<OutboxMessageDto>> GetDueAsync(int take, CancellationToken ct)
    {
        take = take <= 0 ? 50 : Math.Clamp(take, 1, 500);
        var now = DateTime.UtcNow;

        var items = await _db.OutboxMessages
            .AsNoTracking()
            .Where(x => x.Status == (short)OutboxStatus.Pending && x.AvailableAt <= now)
            .OrderBy(x => x.AvailableAt)
            .ThenBy(x => x.OccurredAt)
            .Take(take)
            .ToListAsync(ct);

        return items.Select(m => new OutboxMessageDto(
                Id: m.Id,
                BankId: m.BankId,
                AggregateType: m.AggregateType,
                AggregateId: m.AggregateId,
                MessageType: m.MessageType ?? "",

                // ✅ entity has string -> ToJson(string?) overload
                PayloadJson: JsonDoc.ToJson(m.PayloadJson),
                HeadersJson: JsonDoc.ToJson(m.HeadersJson),

                Status: (OutboxStatus)m.Status,

                OccurredAt: JsonDoc.ToUtcOffset(m.OccurredAt),
                AvailableAt: JsonDoc.ToUtcOffset(m.AvailableAt),
                ProcessedAt: JsonDoc.ToUtcOffset(m.ProcessedAt),
                Error: m.Error
            ))
            .ToList();
    }

    public async Task<bool> TryMarkProcessingAsync(Guid id, CancellationToken ct)
    {
        if (id == Guid.Empty) return false;

        var updated = await _db.OutboxMessages
            .Where(x => x.Id == id && x.Status == (short)OutboxStatus.Pending)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, (short)OutboxStatus.Processing)
                .SetProperty(x => x.Error, (string?)null)
                .SetProperty(x => x.ProcessedAt, (DateTime?)null),
                ct);

        return updated == 1;
    }

    public async Task MarkDoneAsync(Guid id, CancellationToken ct)
    {
        if (id == Guid.Empty) return;

        var now = DateTime.UtcNow;

        await _db.OutboxMessages
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, (short)OutboxStatus.Done)
                .SetProperty(x => x.ProcessedAt, (DateTime?)now)
                .SetProperty(x => x.Error, (string?)null),
                ct);
    }

    public async Task MarkFailedOrRetryAsync(Guid id, string error, TimeSpan? retryDelay, CancellationToken ct)
    {
        if (id == Guid.Empty) return;

        error ??= "Unknown error";
        var now = DateTime.UtcNow;

        if (retryDelay is null || retryDelay.Value <= TimeSpan.Zero)
        {
            await _db.OutboxMessages
                .Where(x => x.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Status, (short)OutboxStatus.Failed)
                    .SetProperty(x => x.ProcessedAt, (DateTime?)now)
                    .SetProperty(x => x.Error, error),
                    ct);
            return;
        }

        var next = now.Add(retryDelay.Value);

        await _db.OutboxMessages
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, (short)OutboxStatus.Pending)
                .SetProperty(x => x.AvailableAt, next)
                .SetProperty(x => x.ProcessedAt, (DateTime?)null)
                .SetProperty(x => x.Error, error),
                ct);
    }
}
