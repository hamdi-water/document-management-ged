using GedBanque.Application.Abstractions.Ocr;

namespace GedBanque.Application.Abstractions.Ocr.Dtos;

public sealed record OcrResultDto(
    Guid Id,
    Guid DocumentVersionId,
    string? Engine,
    string? Language,
    string? TextContent,
    decimal? Confidence,
    DateTimeOffset CreatedAt,
    OcrStatus Status
);
