// ===============================================
// FILE: src/GedBanque.Infrastructure/Extraction/ExtractionStore.cs
// ===============================================
using GedBanque.Application.Abstractions.Extraction;
using GedBanque.Application.Features.Extraction.Dtos;
using GedBanque.Infrastructure.Persistence.DbFirst;
using GedBanque.Infrastructure.Persistence.DbFirst.Entities;
using Microsoft.EntityFrameworkCore;

namespace GedBanque.Infrastructure.Extraction;

public sealed class ExtractionStore : IExtractionStore
{
    // On stocke le "payload json" dans extraction_fields avec une key réservée
    private const string PayloadFieldKey = "__payload_json";

    private readonly BankGradeDbContext _db;

    public ExtractionStore(BankGradeDbContext db) => _db = db;

    public async Task<ExtractionResultDto?> GetRunAsync(Guid runId, CancellationToken ct)
    {
        var run = await _db.Set<ExtractionResult>()
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == runId, ct);

        if (run is null) return null;

        var (payloadJson, fields) = await LoadPayloadAndFieldsAsync(run.Id, ct);
        return ToDto(run, payloadJson, fields);
    }

    public async Task<ExtractionResultDto?> GetLatestRunByVersionAsync(Guid documentVersionId, CancellationToken ct)
    {
        var run = await _db.Set<ExtractionResult>()
            .AsNoTracking()
            .Where(x => x.DocumentVersionId == documentVersionId)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(ct);

        if (run is null) return null;

        var (payloadJson, fields) = await LoadPayloadAndFieldsAsync(run.Id, ct);
        return ToDto(run, payloadJson, fields);
    }

    public async Task<IReadOnlyList<ExtractionResultDto>> ListRunsByVersionAsync(Guid documentVersionId, int take, CancellationToken ct)
    {
        take = Math.Clamp(take <= 0 ? 25 : take, 1, 200);

        var runs = await _db.Set<ExtractionResult>()
            .AsNoTracking()
            .Where(x => x.DocumentVersionId == documentVersionId)
            .OrderByDescending(x => x.CreatedAt)
            .Take(take)
            .ToListAsync(ct);

        // Perf: ici on ne charge pas les fields/payload (lazy).
        return runs.Select(r => ToDto(r, payloadJson: "{}", fields: Array.Empty<ExtractedFieldDto>())).ToList();
    }

    public async Task<Guid> CreateRunAsync(Guid documentVersionId, string extractorVersion, string? payloadJson, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(extractorVersion))
            throw new ArgumentException("extractorVersion is required.", nameof(extractorVersion));

        var id = Guid.NewGuid();

        var run = new ExtractionResult
        {
            Id = id,
            DocumentVersionId = documentVersionId,
            ExtractorVersion = extractorVersion.Trim(),
            Status = (short)ExtractionStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _db.Add(run);
        await _db.SaveChangesAsync(ct);

        if (!string.IsNullOrWhiteSpace(payloadJson))
            await UpsertPayloadAsync(id, payloadJson!, ct);

        return id;
    }

    public async Task SetStatusAsync(Guid runId, ExtractionStatus status, string? payloadJson, CancellationToken ct)
    {
        var run = await _db.Set<ExtractionResult>()
            .SingleOrDefaultAsync(x => x.Id == runId, ct)
            ?? throw new InvalidOperationException($"ExtractionResult not found: {runId}");

        run.Status = (short)status;
        await _db.SaveChangesAsync(ct);

        if (payloadJson is not null)
            await UpsertPayloadAsync(runId, payloadJson, ct);
    }

    public async Task AddFieldsAsync(Guid runId, IReadOnlyList<ExtractedFieldDto> fields, CancellationToken ct)
    {
        if (fields is null || fields.Count == 0) return;

        var now = DateTime.UtcNow;

        var rows = fields
            .Where(f => !string.Equals(f.FieldKey, PayloadFieldKey, StringComparison.OrdinalIgnoreCase))
            .Select(f => new ExtractionField
            {
                Id = f.Id == Guid.Empty ? Guid.NewGuid() : f.Id,
                ExtractionResultId = runId,
                FieldKey = NormalizeRequired(f.FieldKey, "FieldKey"),
                FieldLabel = f.FieldLabel,
                ValueText = f.ValueText,
                ValueJson = NormalizeJson(f.ValueJson),
                Confidence = f.Confidence,
                PageNumber = f.PageNumber,
                BboxJson = NormalizeJson(f.BboxJson),
                CreatedAt = now
            })
            .ToList();

        _db.AddRange(rows);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpsertFieldAsync(Guid runId, ExtractedFieldDto field, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(field.FieldKey))
            throw new ArgumentException("FieldKey is required.", nameof(field));

        // Payload => stockage dédié
        if (string.Equals(field.FieldKey, PayloadFieldKey, StringComparison.OrdinalIgnoreCase))
        {
            await UpsertPayloadAsync(runId, field.ValueJson ?? field.ValueText ?? "{}", ct);
            return;
        }

        // Upsert heuristique: (runId + fieldKey + pageNumber)
        var existing = await _db.Set<ExtractionField>()
            .Where(x => x.ExtractionResultId == runId && x.FieldKey == field.FieldKey)
            .Where(x => x.PageNumber == field.PageNumber)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(ct);

        if (existing is null)
        {
            var row = new ExtractionField
            {
                Id = field.Id == Guid.Empty ? Guid.NewGuid() : field.Id,
                ExtractionResultId = runId,
                FieldKey = NormalizeRequired(field.FieldKey, "FieldKey"),
                FieldLabel = field.FieldLabel,
                ValueText = field.ValueText,
                ValueJson = NormalizeJson(field.ValueJson),
                Confidence = field.Confidence,
                PageNumber = field.PageNumber,
                BboxJson = NormalizeJson(field.BboxJson),
                CreatedAt = DateTime.UtcNow
            };

            _db.Add(row);
        }
        else
        {
            existing.FieldLabel = field.FieldLabel;
            existing.ValueText = field.ValueText;
            existing.ValueJson = NormalizeJson(field.ValueJson);
            existing.Confidence = field.Confidence;
            existing.BboxJson = NormalizeJson(field.BboxJson);
            // createdAt conservé (audit)
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<ExtractedFieldDto>> ListFieldsAsync(Guid runId, CancellationToken ct)
    {
        var rows = await _db.Set<ExtractionField>()
            .AsNoTracking()
            .Where(x => x.ExtractionResultId == runId)
            .Where(x => x.FieldKey != PayloadFieldKey) // on cache le payload
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(ct);

        return rows.Select(ToFieldDto).ToList();
    }

    // ---------------------------
    // Payload helpers (stored as a reserved field)
    // ---------------------------
    private async Task<(string payloadJson, IReadOnlyList<ExtractedFieldDto> fields)> LoadPayloadAndFieldsAsync(Guid runId, CancellationToken ct)
    {
        var rows = await _db.Set<ExtractionField>()
            .AsNoTracking()
            .Where(x => x.ExtractionResultId == runId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(ct);

        string payload = "{}";
        var list = new List<ExtractedFieldDto>(rows.Count);

        foreach (var r in rows)
        {
            if (string.Equals(r.FieldKey, PayloadFieldKey, StringComparison.OrdinalIgnoreCase))
            {
                // payload dans value_json si dispo, sinon value_text
                payload = NormalizeJson(r.ValueJson ?? r.ValueText);
                continue;
            }

            list.Add(ToFieldDto(r));
        }

        return (payload, list);
    }

    private async Task UpsertPayloadAsync(Guid runId, string payloadJson, CancellationToken ct)
    {
        var existing = await _db.Set<ExtractionField>()
            .Where(x => x.ExtractionResultId == runId && x.FieldKey == PayloadFieldKey)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(ct);

        var normalized = NormalizeJson(payloadJson);

        if (existing is null)
        {
            var row = new ExtractionField
            {
                Id = Guid.NewGuid(),
                ExtractionResultId = runId,
                FieldKey = PayloadFieldKey,
                FieldLabel = "payload_json",
                ValueText = null,
                ValueJson = normalized,
                Confidence = null,
                PageNumber = null,
                BboxJson = "{}",
                CreatedAt = DateTime.UtcNow
            };
            _db.Add(row);
        }
        else
        {
            existing.ValueJson = normalized;
        }

        await _db.SaveChangesAsync(ct);
    }

    // ---------------------------
    // Mapping / normalization
    // ---------------------------
    private static ExtractionResultDto ToDto(ExtractionResult run, string payloadJson, IReadOnlyList<ExtractedFieldDto> fields)
        => new(
            Id: run.Id,
            DocumentVersionId: run.DocumentVersionId,
            ExtractorVersion: Normalize(run.ExtractorVersion),
            Status: (ExtractionStatus)run.Status,
            CreatedAt: ToUtcOffset(run.CreatedAt),
            PayloadJson: NormalizeJson(payloadJson),
            Fields: fields
        );

    private static ExtractedFieldDto ToFieldDto(ExtractionField f)
        => new(
            Id: f.Id,
            ExtractionResultId: f.ExtractionResultId,
            FieldKey: NormalizeRequired(f.FieldKey, "FieldKey"),
            FieldLabel: f.FieldLabel,
            ValueText: f.ValueText,
            ValueJson: NormalizeJson(f.ValueJson),
            Confidence: f.Confidence,
            PageNumber: f.PageNumber,
            BboxJson: NormalizeJson(f.BboxJson),
            CreatedAt: ToUtcOffset(f.CreatedAt)
        );

    private static string Normalize(string? s) => string.IsNullOrWhiteSpace(s) ? "Unknown" : s.Trim();

    private static string NormalizeRequired(string? s, string fieldName)
        => string.IsNullOrWhiteSpace(s) ? throw new InvalidOperationException($"{fieldName} cannot be null/empty.") : s.Trim();

    private static string NormalizeJson(string? json) => string.IsNullOrWhiteSpace(json) ? "{}" : json!;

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
}
