
namespace GedBanque.Application.Features.Ingest.Dtos;

public sealed record EmailMessageDto(
    Guid Id,
    Guid IngestJobId,
    string? MessageId,
    string? FromAddress,
    string? ToAddresses,
    string? Subject,
    DateTimeOffset? ReceivedAt,
    string? RawStorageKey,
    DateTimeOffset CreatedAt
);
