namespace GedBanque.Application.Abstractions.Extraction;

public enum ExtractionStatus : short
{
    Pending = 0,
    Running = 1,
    Done = 2,
    Failed = 3
}

public sealed record ExtractionRequest(
    Guid DocumentVersionId,
    string? Language = null,
    string? CorrelationId = null,
    IReadOnlyDictionary<string, string>? Hints = null
);

public sealed record ExtractedField(
    string FieldKey,
    string? FieldLabel = null,
    string? ValueText = null,
    string? ValueJson = null,
    decimal? Confidence = null,
    int? PageNumber = null,
    string? BboxJson = null
);

public sealed record ExtractionRunResult(
    bool Success,
    string ExtractorVersion,
    IReadOnlyList<ExtractedField> Fields,
    string? PayloadJson = null,
    string? Error = null
);
