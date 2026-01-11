
using GedBanque.Application.Abstractions.Ingest;
using GedBanque.Application.Features.Ingest.Dtos;
using GedBanque.Infrastructure.Common;
using GedBanque.Infrastructure.Persistence.DbFirst;
using GedBanque.Infrastructure.Persistence.DbFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace GedBanque.Infrastructure.Ingest.Stores;

public sealed class IngestItemStore : IIngestItemStore
{
    private readonly BankGradeDbContext _db;
    public IngestItemStore(BankGradeDbContext db) => _db = db;

    public async Task<IngestItemDto?> GetAsync(Guid itemId, CancellationToken ct)
    {
        var row = await _db.Set<IngestItem>()
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == itemId, ct);

        return row is null ? null : ToDto(row);
    }

    public async Task<IReadOnlyList<IngestItemDto>> ListByJobAsync(Guid jobId, CancellationToken ct)
    {
        var rows = await _db.Set<IngestItem>()
            .AsNoTracking()
            .Where(x => x.IngestJobId == jobId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);

        return rows.Select(ToDto).ToList();
    }

    public async Task<Guid> AddAsync(Guid jobId, string originalName, string? mimeType, long? size, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(originalName))
            throw new ArgumentException("originalName is required.", nameof(originalName));

        var id = Guid.NewGuid();

        var row = new IngestItem
        {
            Id = id,
            IngestJobId = jobId,
            OriginalName = originalName.Trim(),
            MimeType = mimeType,
            Size = size,
            Status = (short)IngestItemStatus.Pending,
            DocumentId = null,

            // IMPORTANT: jsonb scaffoldé en string
            ErrorsJson = "{}",

            CreatedAt = DateTime.UtcNow
        };

        _db.Add(row);
        await _db.SaveChangesAsync(ct);
        return id;
    }

    public Task MarkIngestedAsync(Guid itemId, Guid documentId, CancellationToken ct)
        => SetStatusAsync(itemId, IngestItemStatus.Ingested, errorsJson: null, documentId, ct);

    public Task MarkRejectedAsync(Guid itemId, string errorsJson, CancellationToken ct)
        => SetStatusAsync(itemId, IngestItemStatus.Rejected, errorsJson, documentId: null, ct);

    public Task MarkFailedAsync(Guid itemId, string errorsJson, CancellationToken ct)
        => SetStatusAsync(itemId, IngestItemStatus.Failed, errorsJson, documentId: null, ct);

    public Task SetStatusAsync(Guid itemId, IngestItemStatus status, string? errorsJson, CancellationToken ct)
        => SetStatusAsync(itemId, status, errorsJson, documentId: null, ct);

    private async Task SetStatusAsync(Guid itemId, IngestItemStatus status, string? errorsJson, Guid? documentId, CancellationToken ct)
    {
        var row = await _db.Set<IngestItem>()
            .SingleOrDefaultAsync(x => x.Id == itemId, ct)
            ?? throw new InvalidOperationException($"IngestItem not found: {itemId}");

        row.Status = (short)status;

        if (documentId is not null)
            row.DocumentId = documentId;

        if (errorsJson is not null)
            row.ErrorsJson = NormalizeJson(errorsJson);

        await _db.SaveChangesAsync(ct);
    }

    private static IngestItemDto ToDto(IngestItem x)
        => new(
            Id: x.Id,
            IngestJobId: x.IngestJobId,
            OriginalName: string.IsNullOrWhiteSpace(x.OriginalName) ? "Unknown" : x.OriginalName!,
            MimeType: x.MimeType,
            Size: x.Size,
            Status: (IngestItemStatus)x.Status,
            DocumentId: x.DocumentId,
            ErrorsJson: NormalizeJson(x.ErrorsJson),
            CreatedAt: EfValueConverters.ToUtcOffset(x.CreatedAt)
        );

    private static string NormalizeJson(string? json)
        => string.IsNullOrWhiteSpace(json) ? "{}" : json.Trim();
}
