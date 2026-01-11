
namespace GedBanque.Application.Features.Ingest.Dtos;

public sealed record ZipArchiveDto(
    Guid Id,
    Guid IngestJobId,
    string ArchiveName,
    string RawStorageKey,
    int? Entries,
    DateTimeOffset CreatedAt
);
