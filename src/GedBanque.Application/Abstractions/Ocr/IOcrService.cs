using GedBanque.Application.Abstractions.Ocr.Dtos;

namespace GedBanque.Application.Abstractions.Ocr;

public interface IOcrService
{
    Task<OcrRunResultDto> RunAndPersistAsync(OcrRunRequest request, CancellationToken ct);

    Task<OcrResultDto?> GetLatestAsync(Guid documentVersionId, CancellationToken ct);
}
