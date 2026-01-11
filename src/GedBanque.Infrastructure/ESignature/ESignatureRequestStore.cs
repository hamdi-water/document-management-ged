
using GedBanque.Application.Abstractions.ESignature;
using GedBanque.Application.Features.ESignature.Dtos;
using GedBanque.Infrastructure.Persistence.DbFirst;
using GedBanque.Infrastructure.Persistence.DbFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace GedBanque.Infrastructure.ESignature;

public sealed class ESignatureRequestStore : IESignatureRequestStore
{
    private readonly BankGradeDbContext _db;

    public ESignatureRequestStore(BankGradeDbContext db) => _db = db;

    public async Task<ESignatureRequestDto?> GetAsync(Guid id, CancellationToken ct)
    {
        var e = await _db.Set<ESignatureRequest>()
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id, ct);

        return e is null ? null : ToDto(e);
    }

    public async Task<ESignatureRequestDto?> FindLatestByExternalIdAsync(string externalId, CancellationToken ct)
    {
        var e = await _db.Set<ESignatureRequest>()
            .AsNoTracking()
            .Where(x => x.ExternalId == externalId)
            .OrderByDescending(x => x.RequestedAt)
            .FirstOrDefaultAsync(ct);

        return e is null ? null : ToDto(e);
    }

    public async Task<IReadOnlyList<ESignatureRequestDto>> ListByLoanFileAsync(Guid loanFileId, CancellationToken ct)
    {
        var rows = await _db.Set<ESignatureRequest>()
            .AsNoTracking()
            .Where(x => x.LoanFileId == loanFileId)
            .OrderByDescending(x => x.RequestedAt)
            .ToListAsync(ct);

        return rows.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<ESignatureRequestDto>> ListByStatusAsync(ESignatureRequestStatus status, int take, CancellationToken ct)
    {
        take = Math.Clamp(take <= 0 ? 50 : take, 1, 500);
        var st = (short)status;

        var rows = await _db.Set<ESignatureRequest>()
            .AsNoTracking()
            .Where(x => x.Status == st)
            .OrderBy(x => x.RequestedAt)
            .Take(take)
            .ToListAsync(ct);

        return rows.Select(ToDto).ToList();
    }

    public async Task<Guid> CreatePendingAsync(Guid loanFileId, string provider, string payloadJson, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(provider))
            throw new ArgumentException("provider is required.", nameof(provider));

        var id = Guid.NewGuid();

        var e = new ESignatureRequest
        {
            Id = id,
            LoanFileId = loanFileId,
            Provider = provider.Trim(),
            ExternalId = null,
            Status = (short)ESignatureRequestStatus.Pending,
            RequestedAt = DateTime.UtcNow,
            CompletedAt = null,
            PayloadJson = NormalizeJson(payloadJson)
        };

        _db.Add(e);
        await _db.SaveChangesAsync(ct);
        return id;
    }

    public async Task MarkSentAsync(Guid id, string externalId, string payloadJson, CancellationToken ct)
    {
        var e = await _db.Set<ESignatureRequest>()
            .SingleOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new InvalidOperationException($"ESignatureRequest not found: {id}");

        e.ExternalId = externalId;
        e.Status = (short)ESignatureRequestStatus.Sent;
        e.PayloadJson = NormalizeJson(payloadJson);

        // si jamais Provider est null en DB (data legacy), on le laisse mais DTO sera safe
        await _db.SaveChangesAsync(ct);
    }

    public async Task MarkCompletedAsync(Guid id, string payloadJson, DateTimeOffset? completedAt, CancellationToken ct)
    {
        var e = await _db.Set<ESignatureRequest>()
            .SingleOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new InvalidOperationException($"ESignatureRequest not found: {id}");

        e.Status = (short)ESignatureRequestStatus.Completed;
        e.CompletedAt = (completedAt ?? DateTimeOffset.UtcNow).UtcDateTime;
        e.PayloadJson = NormalizeJson(payloadJson);

        await _db.SaveChangesAsync(ct);
    }

    public async Task MarkFailedAsync(Guid id, string payloadJson, CancellationToken ct)
    {
        var e = await _db.Set<ESignatureRequest>()
            .SingleOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new InvalidOperationException($"ESignatureRequest not found: {id}");

        e.Status = (short)ESignatureRequestStatus.Failed;
        e.CompletedAt ??= DateTime.UtcNow;
        e.PayloadJson = NormalizeJson(payloadJson);

        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdatePayloadAsync(Guid id, string payloadJson, CancellationToken ct)
    {
        var e = await _db.Set<ESignatureRequest>()
            .SingleOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new InvalidOperationException($"ESignatureRequest not found: {id}");

        e.PayloadJson = NormalizeJson(payloadJson);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> UpdateStatusByExternalIdAsync(
        string externalId,
        ESignatureRequestStatus status,
        string payloadJson,
        DateTimeOffset? completedAt,
        CancellationToken ct)
    {
        var e = await _db.Set<ESignatureRequest>()
            .Where(x => x.ExternalId == externalId)
            .OrderByDescending(x => x.RequestedAt)
            .FirstOrDefaultAsync(ct);

        if (e is null) return false;

        e.Status = (short)status;
        e.PayloadJson = NormalizeJson(payloadJson);

        if (status is ESignatureRequestStatus.Completed or ESignatureRequestStatus.Failed)
            e.CompletedAt = (completedAt ?? DateTimeOffset.UtcNow).UtcDateTime;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static ESignatureRequestDto ToDto(ESignatureRequest e)
    {
        var requestedAt = ToUtcOffset(e.RequestedAt);
        var completedAt = e.CompletedAt.HasValue ? ToUtcOffset(e.CompletedAt.Value) : (DateTimeOffset?)null;

        var provider = NormalizeProvider(e.Provider);

        return new ESignatureRequestDto(
            Id: e.Id,
            LoanFileId: e.LoanFileId,
            Provider: provider,
            ExternalId: e.ExternalId,
            Status: (ESignatureRequestStatus)e.Status,
            RequestedAt: requestedAt,
            CompletedAt: completedAt,
            PayloadJson: NormalizeJson(e.PayloadJson)
        );
    }

    private static string NormalizeProvider(string? provider)
        => string.IsNullOrWhiteSpace(provider) ? "Unknown" : provider.Trim();

    private static DateTimeOffset ToUtcOffset(DateTime dt)
    {
        var utc = dt.Kind switch
        {
            DateTimeKind.Utc => dt,
            DateTimeKind.Local => dt.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dt, DateTimeKind.Utc)
        };

        return new DateTimeOffset(utc);
    }

    private static string NormalizeJson(string? json)
        => string.IsNullOrWhiteSpace(json) ? "{}" : json!;
}
