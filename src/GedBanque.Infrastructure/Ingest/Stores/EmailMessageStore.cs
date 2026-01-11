
using GedBanque.Application.Abstractions.Ingest.Email;
using GedBanque.Application.Features.Ingest.Dtos;
using GedBanque.Infrastructure.Common;
using GedBanque.Infrastructure.Persistence.DbFirst;
using GedBanque.Infrastructure.Persistence.DbFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace GedBanque.Infrastructure.Ingest.Stores;

public sealed class EmailMessageStore : IEmailMessageStore
{
    private readonly BankGradeDbContext _db;
    public EmailMessageStore(BankGradeDbContext db) => _db = db;

    public async Task<EmailMessageDto?> GetByJobAsync(Guid jobId, CancellationToken ct)
    {
        var row = await _db.Set<EmailMessage>()
            .AsNoTracking()
            .Where(x => x.IngestJobId == jobId)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(ct);

        return row is null ? null : ToDto(row);
    }

    public async Task<Guid> UpsertAsync(Guid jobId, string? messageId, string? from, string? to, string? subject, DateTimeOffset? receivedAt, string? rawStorageKey, CancellationToken ct)
    {
        var existing = await _db.Set<EmailMessage>()
            .Where(x => x.IngestJobId == jobId)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(ct);

        if (existing is null)
        {
            var id = Guid.NewGuid();
            var row = new EmailMessage
            {
                Id = id,
                IngestJobId = jobId,
                MessageId = messageId,
                FromAddress = from,
                ToAddresses = to,
                Subject = subject,
                ReceivedAt = receivedAt?.UtcDateTime,
                RawStorageKey = rawStorageKey,
                CreatedAt = DateTime.UtcNow
            };

            _db.Add(row);
            await _db.SaveChangesAsync(ct);
            return id;
        }

        existing.MessageId = messageId ?? existing.MessageId;
        existing.FromAddress = from ?? existing.FromAddress;
        existing.ToAddresses = to ?? existing.ToAddresses;
        existing.Subject = subject ?? existing.Subject;
        existing.ReceivedAt = receivedAt?.UtcDateTime ?? existing.ReceivedAt;
        existing.RawStorageKey = rawStorageKey ?? existing.RawStorageKey;

        await _db.SaveChangesAsync(ct);
        return existing.Id;
    }

    private static EmailMessageDto ToDto(EmailMessage x)
        => new(
            Id: x.Id,
            IngestJobId: x.IngestJobId,
            MessageId: x.MessageId,
            FromAddress: x.FromAddress,
            ToAddresses: x.ToAddresses,
            Subject: x.Subject,
            ReceivedAt: x.ReceivedAt is null ? null : EfValueConverters.ToUtcOffset(x.ReceivedAt.Value),
            RawStorageKey: x.RawStorageKey,
            CreatedAt: EfValueConverters.ToUtcOffset(x.CreatedAt)
        );
}
