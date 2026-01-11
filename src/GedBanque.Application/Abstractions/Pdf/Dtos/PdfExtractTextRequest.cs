namespace GedBanque.Application.Abstractions.Pdf.Dtos;

public sealed record PdfExtractTextRequest(
    byte[] Content,
    string FileName,
    string MimeType,
    int? MaxPages = null
);
