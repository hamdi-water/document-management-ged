namespace GedBanque.Application.Features.Extraction.Dtos;

public sealed record ExtractedFieldDto(
    Guid Id,
    Guid ExtractionResultId,
    string FieldKey,
    string? FieldLabel,
    string? ValueText,
    string? ValueJson,
    decimal? Confidence,
    int? PageNumber,
    string? BboxJson,
    DateTimeOffset CreatedAt
);
