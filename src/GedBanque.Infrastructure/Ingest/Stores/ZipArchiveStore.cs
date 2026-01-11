
using GedBanque.Application.Abstractions.Ingest.BatchZip;
using GedBanque.Application.Features.Ingest.Dtos;
using GedBanque.Infrastructure.Common;
using GedBanque.Infrastructure.Persistence.DbFirst;
using GedBanque.Infrastructure.Persistence.DbFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace GedBanque.Infrastructure.Ingest.Stores;

public sealed class ZipArchiveStore : IZipArchiveStore
{
    private readonly BankGradeDbContext _db;
    public ZipArchiveStore(BankGradeDbContext db) => _db = db;

    public async Task<ZipArchiveDto?> GetByJobAsync(Guid jobId, CancellationToken ct)
    {
        var row = await _db.Set<ZipArchive>()
            .AsNoTracking()
            .Where(x => x.IngestJobId == jobId)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(ct);

        return row is null ? null : ToDto(row);
    }

    public async Task<Guid> UpsertAsync(Guid jobId, string archiveName, string rawStorageKey, int? entries, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(archiveName))
            throw new ArgumentException("archiveName is required.", nameof(archiveName));
        if (string.IsNullOrWhiteSpace(rawStorageKey))
            throw new ArgumentException("rawStorageKey is required.", nameof(rawStorageKey));

        var existing = await _db.Set<ZipArchive>()
            .Where(x => x.IngestJobId == jobId)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(ct);

        if (existing is null)
        {
            var id = Guid.NewGuid();
            var row = new ZipArchive
            {
                Id = id,
                IngestJobId = jobId,
                ArchiveName = archiveName.Trim(),
                RawStorageKey = rawStorageKey.Trim(),
                Entries = entries,
                CreatedAt = DateTime.UtcNow
            };

            _db.Add(row);
            await _db.SaveChangesAsync(ct);
            return id;
        }

        existing.ArchiveName = archiveName.Trim();
        existing.RawStorageKey = rawStorageKey.Trim();
        existing.Entries = entries;

        await _db.SaveChangesAsync(ct);
        return existing.Id;
    }

    private static ZipArchiveDto ToDto(ZipArchive x)
        => new(
            Id: x.Id,
            IngestJobId: x.IngestJobId,
            ArchiveName: x.ArchiveName ?? "archive.zip",
            RawStorageKey: x.RawStorageKey ?? "",
            Entries: x.Entries,
            CreatedAt: EfValueConverters.ToUtcOffset(x.CreatedAt)
        );
}
