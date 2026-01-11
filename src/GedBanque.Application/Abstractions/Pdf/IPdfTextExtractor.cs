using GedBanque.Application.Abstractions.Pdf.Dtos;

namespace GedBanque.Application.Abstractions.Pdf;

public interface IPdfTextExtractor
{
    string Name { get; }

    Task<PdfExtractTextResultDto> ExtractTextAsync(PdfExtractTextRequest request, CancellationToken ct);
}
