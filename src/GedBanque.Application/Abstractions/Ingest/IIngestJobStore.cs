
using GedBanque.Application.Abstractions.Ingest;
using GedBanque.Application.Features.Ingest.Dtos;

namespace GedBanque.Application.Abstractions.Ingest;

public interface IIngestJobStore
{
    Task<IngestJobDto?> GetAsync(Guid jobId, CancellationToken ct);

    Task<IReadOnlyList<IngestJobDto>> ListByBankAsync(Guid bankId, int take, CancellationToken ct);

    Task<Guid> CreateAsync(
        Guid bankId,
        IngestSourceType sourceType,
        Guid? createdByUserId,
        string? dataJson,
        CancellationToken ct);

    Task SetStatusAsync(Guid jobId, IngestJobStatus status, CancellationToken ct);

    Task StartAsync(Guid jobId, CancellationToken ct);

    Task FinishAsync(Guid jobId, IngestJobStatus finalStatus, string? dataJson, CancellationToken ct);

    Task UpsertDataAsync(Guid jobId, string dataJson, CancellationToken ct);
}
