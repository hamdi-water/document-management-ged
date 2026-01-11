
using GedBanque.Application.Features.Ingest.Dtos;

namespace GedBanque.Application.Abstractions.Ingest.Scanning;

public interface IScanSessionStore
{
    Task<ScanSessionDto?> GetByJobAsync(Guid jobId, CancellationToken ct);

    Task<Guid> UpsertAsync(
        Guid jobId,
        string? deviceId,
        string? deviceType,
        Guid? operatorUserId,
        CancellationToken ct);
}
