using GedBanque.Application.Abstractions.Extraction;
using GedBanque.Infrastructure.Extraction.Internal;

namespace GedBanque.Infrastructure.Extraction.Dummy;

public sealed class DummyExtractionEngine : IExtractionEngine
{
    public string EngineName => "Dummy";

    public Task<ExtractionRunResult> ExtractAsync(ExtractionRequest request, CancellationToken ct)
    {
        // Dummy output: utile pour tester le flow end-to-end.
        var fields = new List<ExtractedField>
        {
            new(FieldKey: "DOC_VERSION_ID", FieldLabel: "DocumentVersionId", ValueText: request.DocumentVersionId.ToString(), Confidence: 1.0m),
            new(FieldKey: "LANG", FieldLabel: "Language", ValueText: request.Language ?? "unknown", Confidence: 0.50m)
        };

        var payload = ExtractionJson.Serialize(new
        {
            engine = EngineName,
            extractorVersion = "dummy-1.0.0",
            documentVersionId = request.DocumentVersionId,
            extractedAtUtc = DateTimeOffset.UtcNow
        });

        return Task.FromResult(new ExtractionRunResult(
            Success: true,
            ExtractorVersion: "dummy-1.0.0",
            Fields: fields,
            PayloadJson: payload
        ));
    }
}
