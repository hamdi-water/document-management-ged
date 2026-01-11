using System.Text;
using GedBanque.Application.Abstractions.Ocr;
using GedBanque.Application.Abstractions.Ocr.Dtos;

namespace GedBanque.Infrastructure.Ocr.Engines;

public sealed class DummyOcrEngine : IOcrEngine
{
    public string Name => "dummy";

    public Task<OcrRunResultDto> RunAsync(OcrRunRequest request, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        var mime = request.MimeType?.Trim().ToLowerInvariant() ?? "";
        string? text = null;

        var isText =
            mime.StartsWith("text/") ||
            mime is "application/json" or "application/xml";

        if (isText && request.Content is { Length: > 0 })
        {
            // best-effort UTF-8
            text = Encoding.UTF8.GetString(request.Content);
        }

        var result = new OcrRunResultDto(
            DocumentVersionId: request.DocumentVersionId,
            Engine: Name,
            Language: request.LanguageHint,
            TextContent: string.IsNullOrWhiteSpace(text) ? null : text,
            Confidence: isText ? 1.00m : null
        );

        return Task.FromResult(result);
    }
}
