
using GedBanque.Application.Abstractions.Ingest;
using GedBanque.Application.Abstractions.Ingest.Scanning;

namespace GedBanque.Infrastructure.Ingest.Scanning;

public sealed class ScanIngestOrchestrator
{
    private readonly IIngestJobStore _jobs;
    private readonly IIngestItemStore _items;
    private readonly IScanSessionStore _scans;

    public ScanIngestOrchestrator(IIngestJobStore jobs, IIngestItemStore items, IScanSessionStore scans)
    {
        _jobs = jobs;
        _items = items;
        _scans = scans;
    }

    public async Task<Guid> CreateScanJobAsync(
        Guid bankId,
        Guid? createdByUserId,
        string? deviceId,
        string? deviceType,
        Guid? operatorUserId,
        IReadOnlyList<ScannedFileMeta> pagesOrFiles,
        CancellationToken ct)
    {
        var jobId = await _jobs.CreateAsync(bankId, IngestSourceType.Scan, createdByUserId, dataJson: "{}", ct);

        await _scans.UpsertAsync(jobId, deviceId, deviceType, operatorUserId, ct);

        foreach (var p in pagesOrFiles ?? Array.Empty<ScannedFileMeta>())
            await _items.AddAsync(jobId, p.FileName, p.MimeType, p.Size, ct);

        return jobId;
    }
}

public sealed record ScannedFileMeta(string FileName, string? MimeType, long? Size);
