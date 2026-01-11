using GedBanque.Application.Abstractions.Pdf;
using GedBanque.Application.Abstractions.Pdf.Dtos;

namespace GedBanque.Infrastructure.Pdf.Engines;


public sealed class DummyPdfTextExtractor : IPdfTextExtractor
{
    public string Name => "dummy";

    public Task<PdfExtractTextResultDto> ExtractTextAsync(PdfExtractTextRequest request, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        return Task.FromResult(new PdfExtractTextResultDto(
            Success: false,
            Engine: Name,
            Pages: null,
            Text: null,
            Error: "No PDF extractor installed (dummy engine)."
        ));
    }
}
