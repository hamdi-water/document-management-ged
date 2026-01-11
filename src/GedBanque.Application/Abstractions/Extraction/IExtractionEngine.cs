namespace GedBanque.Application.Abstractions.Extraction;

public interface IExtractionEngine
{
    string EngineName { get; }

    Task<ExtractionRunResult> ExtractAsync(ExtractionRequest request, CancellationToken ct);
}
