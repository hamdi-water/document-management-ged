
using GedBanque.Application.Abstractions.Ingest;
using GedBanque.Application.Features.Ingest.Dtos;
using GedBanque.Infrastructure.Common;
using GedBanque.Infrastructure.Persistence.DbFirst;
using GedBanque.Infrastructure.Persistence.DbFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace GedBanque.Infrastructure.Ingest.Stores;

public sealed class IngestJobStore : IIngestJobStore
{
    private readonly BankGradeDbContext _db;
    public IngestJobStore(BankGradeDbContext db) => _db = db;

    public async Task<IngestJobDto?> GetAsync(Guid jobId, CancellationToken ct)
    {
        var row = await _db.Set<IngestJob>()
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == jobId, ct);

        return row is null ? null : ToDto(row);
    }

    public async Task<IReadOnlyList<IngestJobDto>> ListByBankAsync(Guid bankId, int take, CancellationToken ct)
    {
        take = Math.Clamp(take <= 0 ? 25 : take, 1, 200);

        var rows = await _db.Set<IngestJob>()
            .AsNoTracking()
            .Where(x => x.BankId == bankId)
            .OrderByDescending(x => x.CreatedAt)
            .Take(take)
            .ToListAsync(ct);

        return rows.Select(ToDto).ToList();
    }

    public async Task<Guid> CreateAsync(
        Guid bankId,
        IngestSourceType sourceType,
        Guid? createdByUserId,
        string? dataJson,
        CancellationToken ct)
    {
        var id = Guid.NewGuid();

        var row = new IngestJob
        {
            Id = id,
            BankId = bankId,
            SourceType = (short)sourceType,
            Status = (short)IngestJobStatus.Pending,
            CreatedByUserId = createdByUserId,

            // IMPORTANT: jsonb scaffoldé en string => stocker string
            DataJson = NormalizeJson(dataJson),

            CreatedAt = DateTime.UtcNow,
            StartedAt = null,
            FinishedAt = null
        };

        _db.Add(row);
        await _db.SaveChangesAsync(ct);
        return id;
    }

    public async Task SetStatusAsync(Guid jobId, IngestJobStatus status, CancellationToken ct)
    {
        var row = await _db.Set<IngestJob>()
            .SingleOrDefaultAsync(x => x.Id == jobId, ct)
            ?? throw new InvalidOperationException($"IngestJob not found: {jobId}");

        row.Status = (short)status;
        await _db.SaveChangesAsync(ct);
    }

    public async Task StartAsync(Guid jobId, CancellationToken ct)
    {
        var row = await _db.Set<IngestJob>()
            .SingleOrDefaultAsync(x => x.Id == jobId, ct)
            ?? throw new InvalidOperationException($"IngestJob not found: {jobId}");

        row.Status = (short)IngestJobStatus.Running;
        row.StartedAt ??= DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
    }

    public async Task FinishAsync(Guid jobId, IngestJobStatus finalStatus, string? dataJson, CancellationToken ct)
    {
        var row = await _db.Set<IngestJob>()
            .SingleOrDefaultAsync(x => x.Id == jobId, ct)
            ?? throw new InvalidOperationException($"IngestJob not found: {jobId}");

        row.Status = (short)finalStatus;
        row.FinishedAt = DateTime.UtcNow;

        if (dataJson is not null)
            row.DataJson = NormalizeJson(dataJson);

        await _db.SaveChangesAsync(ct);
    }

    public async Task UpsertDataAsync(Guid jobId, string dataJson, CancellationToken ct)
    {
        var row = await _db.Set<IngestJob>()
            .SingleOrDefaultAsync(x => x.Id == jobId, ct)
            ?? throw new InvalidOperationException($"IngestJob not found: {jobId}");

        row.DataJson = NormalizeJson(dataJson);
        await _db.SaveChangesAsync(ct);
    }

    private static IngestJobDto ToDto(IngestJob x)
        => new(
            Id: x.Id,
            BankId: x.BankId,
            SourceType: (IngestSourceType)x.SourceType,
            Status: (IngestJobStatus)x.Status,
            CreatedByUserId: x.CreatedByUserId,
            DataJson: NormalizeJson(x.DataJson),
            CreatedAt: EfValueConverters.ToUtcOffset(x.CreatedAt),
            StartedAt: EfValueConverters.ToUtcOffset(x.StartedAt),
            FinishedAt: EfValueConverters.ToUtcOffset(x.FinishedAt)
        );

    private static string NormalizeJson(string? json)
        => string.IsNullOrWhiteSpace(json) ? "{}" : json.Trim();
}
