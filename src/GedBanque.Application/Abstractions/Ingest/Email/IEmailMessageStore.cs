
using GedBanque.Application.Features.Ingest.Dtos;

namespace GedBanque.Application.Abstractions.Ingest.Email;

public interface IEmailMessageStore
{
    Task<EmailMessageDto?> GetByJobAsync(Guid jobId, CancellationToken ct);

    Task<Guid> UpsertAsync(
        Guid jobId,
        string? messageId,
        string? from,
        string? to,
        string? subject,
        DateTimeOffset? receivedAt,
        string? rawStorageKey,
        CancellationToken ct);
}
