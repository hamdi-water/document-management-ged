using GedBanque.Application.Abstractions.Pdf.Dtos;

namespace GedBanque.Application.Abstractions.Pdf;

public interface IPdfService
{
    Task<PdfExtractTextResultDto> ExtractTextAsync(PdfExtractTextRequest request, CancellationToken ct);
}
