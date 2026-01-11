
using GedBanque.Application.Features.Ingest.Dtos;

namespace GedBanque.Application.Abstractions.Ingest.BatchZip;

public interface IZipArchiveStore
{
    Task<ZipArchiveDto?> GetByJobAsync(Guid jobId, CancellationToken ct);

    Task<Guid> UpsertAsync(
        Guid jobId,
        string archiveName,
        string rawStorageKey,
        int? entries,
        CancellationToken ct);
}
