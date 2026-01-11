
using GedBanque.Application.Abstractions.Ingest;
using GedBanque.Application.Features.Ingest.Dtos;

namespace GedBanque.Application.Abstractions.Ingest;

public interface IIngestItemStore
{
    Task<IngestItemDto?> GetAsync(Guid itemId, CancellationToken ct);

    Task<IReadOnlyList<IngestItemDto>> ListByJobAsync(Guid jobId, CancellationToken ct);

    Task<Guid> AddAsync(
        Guid jobId,
        string originalName,
        string? mimeType,
        long? size,
        CancellationToken ct);

    Task MarkIngestedAsync(Guid itemId, Guid documentId, CancellationToken ct);

    Task MarkRejectedAsync(Guid itemId, string errorsJson, CancellationToken ct);

    Task MarkFailedAsync(Guid itemId, string errorsJson, CancellationToken ct);

    Task SetStatusAsync(Guid itemId, IngestItemStatus status, string? errorsJson, CancellationToken ct);
}
