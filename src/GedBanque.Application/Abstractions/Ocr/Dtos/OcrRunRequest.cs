namespace GedBanque.Application.Abstractions.Ocr.Dtos;

public sealed record OcrRunRequest(
    Guid DocumentVersionId,
    byte[] Content,
    string FileName,
    string MimeType,
    string? LanguageHint = null,
    string? Engine = null
);
