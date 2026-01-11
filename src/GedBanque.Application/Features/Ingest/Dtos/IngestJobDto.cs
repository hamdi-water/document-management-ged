
using GedBanque.Application.Abstractions.Ingest;

namespace GedBanque.Application.Features.Ingest.Dtos;

public sealed record IngestJobDto(
    Guid Id,
    Guid BankId,
    IngestSourceType SourceType,
    IngestJobStatus Status,
    Guid? CreatedByUserId,
    string DataJson,
    DateTimeOffset CreatedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? FinishedAt
);
