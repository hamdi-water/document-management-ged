namespace GedBanque.Application.Abstractions.Pdf.Dtos;

public sealed record PdfExtractTextResultDto(
    bool Success,
    string Engine,
    int? Pages,
    string? Text,
    string? Error
);
