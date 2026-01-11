
namespace GedBanque.Application.Features.Ingest.Dtos;

public sealed record ScanSessionDto(
    Guid Id,
    Guid IngestJobId,
    string? DeviceId,
    string? DeviceType,
    Guid? OperatorUserId,
    DateTimeOffset CreatedAt
);
