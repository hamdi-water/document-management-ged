namespace GedBanque.Application.Abstractions.Ocr.Dtos;

public sealed record OcrRunResultDto(
    Guid DocumentVersionId,
    string Engine,
    string? Language,
    string? TextContent,
    decimal? Confidence
);
