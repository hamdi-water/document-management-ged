using GedBanque.Application.Abstractions.Pdf;
using GedBanque.Application.Abstractions.Pdf.Dtos;
using PdfSharpCore.Pdf;
using System.Text;
using UglyToad.PdfPig;

namespace GedBanque.Infrastructure.Pdf.Engines;

public sealed class PdfPigTextExtractor : IPdfTextExtractor
{
    public string Name => "pdfpig";

    public Task<PdfExtractTextResultDto> ExtractTextAsync(PdfExtractTextRequest request, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        try
        {
            using var doc = PdfDocument.Open(request.Content);

            var maxPages = request.MaxPages;
            if (maxPages is null || maxPages <= 0) maxPages = doc.NumberOfPages;

            var take = Math.Min(doc.NumberOfPages, maxPages.Value);
            var sb = new StringBuilder(capacity: 16_384);

            for (var i = 1; i <= take; i++)
            {
                ct.ThrowIfCancellationRequested();
                var page = doc.GetPage(i);
                var text = page.Text;

                if (!string.IsNullOrWhiteSpace(text))
                {
                    sb.AppendLine(text.TrimEnd());
                    sb.AppendLine();
                }
            }

            return Task.FromResult(new PdfExtractTextResultDto(
                Success: true,
                Engine: Name,
                Pages: doc.NumberOfPages,
                Text: sb.Length == 0 ? null : sb.ToString(),
                Error: null
            ));
        }
        catch (Exception ex)
        {
            return Task.FromResult(new PdfExtractTextResultDto(
                Success: false,
                Engine: Name,
                Pages: null,
                Text: null,
                Error: ex.Message
            ));
        }
    }
}
