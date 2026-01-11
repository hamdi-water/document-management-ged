
using GedBanque.Application.Abstractions.Ingest;

namespace GedBanque.Application.Features.Ingest.Dtos;

public sealed record IngestItemDto(
    Guid Id,
    Guid IngestJobId,
    string OriginalName,
    string? MimeType,
    long? Size,
    IngestItemStatus Status,
    Guid? DocumentId,
    string ErrorsJson,
    DateTimeOffset CreatedAt
);
