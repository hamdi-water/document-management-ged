
using GedBanque.Application.Abstractions.Ingest.Scanning;
using GedBanque.Application.Features.Ingest.Dtos;
using GedBanque.Infrastructure.Common;
using GedBanque.Infrastructure.Persistence.DbFirst;
using GedBanque.Infrastructure.Persistence.DbFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace GedBanque.Infrastructure.Ingest.Stores;

public sealed class ScanSessionStore : IScanSessionStore
{
    private readonly BankGradeDbContext _db;
    public ScanSessionStore(BankGradeDbContext db) => _db = db;

    public async Task<ScanSessionDto?> GetByJobAsync(Guid jobId, CancellationToken ct)
    {
        var row = await _db.Set<ScanSession>()
            .AsNoTracking()
            .Where(x => x.IngestJobId == jobId)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(ct);

        return row is null ? null : ToDto(row);
    }

    public async Task<Guid> UpsertAsync(Guid jobId, string? deviceId, string? deviceType, Guid? operatorUserId, CancellationToken ct)
    {
        var existing = await _db.Set<ScanSession>()
            .Where(x => x.IngestJobId == jobId)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(ct);

        if (existing is null)
        {
            var id = Guid.NewGuid();
            var row = new ScanSession
            {
                Id = id,
                IngestJobId = jobId,
                DeviceId = deviceId,
                DeviceType = deviceType,
                OperatorUserId = operatorUserId,
                CreatedAt = DateTime.UtcNow
            };

            _db.Add(row);
            await _db.SaveChangesAsync(ct);
            return id;
        }

        existing.DeviceId = deviceId ?? existing.DeviceId;
        existing.DeviceType = deviceType ?? existing.DeviceType;
        existing.OperatorUserId = operatorUserId ?? existing.OperatorUserId;

        await _db.SaveChangesAsync(ct);
        return existing.Id;
    }

    private static ScanSessionDto ToDto(ScanSession x)
        => new(
            Id: x.Id,
            IngestJobId: x.IngestJobId,
            DeviceId: x.DeviceId,
            DeviceType: x.DeviceType,
            OperatorUserId: x.OperatorUserId,
            CreatedAt: EfValueConverters.ToUtcOffset(x.CreatedAt)
        );
}
