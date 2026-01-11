
using GedBanque.Application.Abstractions.Ingest;
using GedBanque.Application.Abstractions.Ingest.BatchZip;

namespace GedBanque.Infrastructure.Ingest.BatchZip;

public sealed class ZipIngestOrchestrator
{
    private readonly IIngestJobStore _jobs;
    private readonly IIngestItemStore _items;
    private readonly IZipArchiveStore _zips;

    public ZipIngestOrchestrator(IIngestJobStore jobs, IIngestItemStore items, IZipArchiveStore zips)
    {
        _jobs = jobs;
        _items = items;
        _zips = zips;
    }

    public async Task<Guid> CreateZipJobAsync(
        Guid bankId,
        Guid? createdByUserId,
        string archiveName,
        string rawStorageKey,
        int? entries,
        IReadOnlyList<ZipEntryMeta> files,
        CancellationToken ct)
    {
        var jobId = await _jobs.CreateAsync(bankId, IngestSourceType.Zip, createdByUserId, dataJson: "{}", ct);

        await _zips.UpsertAsync(jobId, archiveName, rawStorageKey, entries, ct);

        foreach (var f in files ?? Array.Empty<ZipEntryMeta>())
            await _items.AddAsync(jobId, f.FileName, f.MimeType, f.Size, ct);

        return jobId;
    }
}

public sealed record ZipEntryMeta(string FileName, string? MimeType, long? Size);
