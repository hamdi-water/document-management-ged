using GedBanque.Application.Abstractions.Pdf;
using GedBanque.Application.Abstractions.Pdf.Dtos;
using GedBanque.Infrastructure.Options.Pdf;
using Microsoft.Extensions.Options;

namespace GedBanque.Infrastructure.Pdf;

public sealed class PdfService : IPdfService
{
    private readonly IReadOnlyDictionary<string, IPdfTextExtractor> _extractors;
    private readonly PdfOptions _options;

    public PdfService(IEnumerable<IPdfTextExtractor> extractors, IOptions<PdfOptions> options)
    {
        _extractors = extractors
            .GroupBy(e => e.Name.Trim().ToLowerInvariant())
            .ToDictionary(g => g.Key, g => g.First());

        _options = options.Value;
    }

    public Task<PdfExtractTextResultDto> ExtractTextAsync(PdfExtractTextRequest request, CancellationToken ct)
    {
        if (request is null) throw new ArgumentNullException(nameof(request));
        if (request.Content is null) throw new ArgumentException("Content is required.", nameof(request));
        if (request.Content.Length == 0) throw new ArgumentException("Content is empty.", nameof(request));
        if (request.Content.Length > _options.MaxBytes) throw new ArgumentException($"PDF too large (>{_options.MaxBytes} bytes).", nameof(request));

        var maxPages = request.MaxPages ?? _options.DefaultMaxPages;

        var normalized = request with { MaxPages = maxPages };

        // pick engine: if configured but missing => fallback
        var wanted = (_options.DefaultTextExtractor ?? "dummy").Trim().ToLowerInvariant();
        if (_extractors.TryGetValue(wanted, out var extractor))
            return extractor.ExtractTextAsync(normalized, ct);

        // fallback to any available
        var first = _extractors.Values.FirstOrDefault();
        if (first is null)
        {
            return Task.FromResult(new PdfExtractTextResultDto(
                Success: false,
                Engine: "none",
                Pages: null,
                Text: null,
                Error: "No PDF extractor registered."
            ));
        }

        return first.ExtractTextAsync(normalized, ct);
    }
}
