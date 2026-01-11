
namespace GedBanque.Application.Features.Integrations.Dtos;

public sealed record ExistingGedDocumentMetadataDto(
    string ExternalId,
    string Title,
    string? Type,
    string? Status,
    string? ExtraJson
);

public sealed record ExistingGedUploadRequestDto(
    string Title,
    string? Type,
    string FileName,
    string MimeType,
    byte[] Content,
    string? ExtraJson
);

public sealed record ExistingGedUploadResultDto(
    string ExternalId,
    string Status,
    string? ExtraJson
);
