using GedBanque.Application.Abstractions.Ocr.Dtos;

namespace GedBanque.Application.Abstractions.Ocr;

public interface IOcrEngine
{
    string Name { get; }

    Task<OcrRunResultDto> RunAsync(OcrRunRequest request, CancellationToken ct);
}
