using GedBanque.Application.Abstractions.Extraction;

namespace GedBanque.Application.Features.Extraction.Dtos;

public sealed record ExtractionResultDto(
    Guid Id,
    Guid DocumentVersionId,
    string ExtractorVersion,
    ExtractionStatus Status,
    DateTimeOffset CreatedAt,
    string PayloadJson,
    IReadOnlyList<ExtractedFieldDto> Fields
);
