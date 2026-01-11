using GedBanque.Application.Abstractions.Ocr;
using GedBanque.Application.Abstractions.Ocr.Dtos;
using GedBanque.Infrastructure.Options.Ocr;
using GedBanque.Infrastructure.Persistence.DbFirst;
using GedBanque.Infrastructure.Persistence.DbFirst.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GedBanque.Infrastructure.Ocr;

public sealed class OcrService : IOcrService
{
    private readonly BankGradeDbContext _db;
    private readonly IReadOnlyDictionary<string, IOcrEngine> _engines;
    private readonly OcrOptions _options;

    public OcrService(
        BankGradeDbContext db,
        IEnumerable<IOcrEngine> engines,
        IOptions<OcrOptions> options)
    {
        _db = db;

        _engines = engines
            .GroupBy(e => e.Name.Trim().ToLowerInvariant())
            .ToDictionary(g => g.Key, g => g.First());

        _options = options.Value;
    }

    public async Task<OcrRunResultDto> RunAndPersistAsync(OcrRunRequest request, CancellationToken ct)
    {
        if (request is null) throw new ArgumentNullException(nameof(request));
        if (request.DocumentVersionId == Guid.Empty) throw new ArgumentException("DocumentVersionId is required.", nameof(request));
        if (request.Content is null) throw new ArgumentException("Content is required.", nameof(request));
        if (request.Content.Length == 0) throw new ArgumentException("Content is empty.", nameof(request));
        if (request.Content.Length > _options.MaxBytes) throw new ArgumentException($"Content too large (>{_options.MaxBytes} bytes).", nameof(request));

        var engineName = (request.Engine ?? _options.DefaultEngine).Trim().ToLowerInvariant();
        if (!_engines.TryGetValue(engineName, out var engine))
            throw new InvalidOperationException($"OCR engine '{engineName}' not registered.");

        // mark pending
        await SetOcrStatusAsync(request.DocumentVersionId, OcrStatus.Pending, ct);

        try
        {
            var runResult = await engine.RunAsync(request, ct);

            await UpsertOcrResultAsync(
                documentVersionId: request.DocumentVersionId,
                engine: runResult.Engine,
                language: runResult.Language,
                textContent: runResult.TextContent,
                confidence: runResult.Confidence,
                ct: ct);

            await SetOcrStatusAsync(request.DocumentVersionId, OcrStatus.Done, ct);

            return runResult;
        }
        catch
        {
            await SetOcrStatusAsync(request.DocumentVersionId, OcrStatus.Failed, ct);
            throw;
        }
    }

    public async Task<OcrResultDto?> GetLatestAsync(Guid documentVersionId, CancellationToken ct)
    {
        if (documentVersionId == Guid.Empty) return null;

        var result = await _db.OcrResults
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.DocumentVersionId == documentVersionId, ct);

        if (result is null) return null;

        var status = await _db.DocumentVersions
            .AsNoTracking()
            .Where(x => x.Id == documentVersionId)
            .Select(x => (short?)x.OcrStatus)
            .FirstOrDefaultAsync(ct);

        return new OcrResultDto(
            Id: result.Id,
            DocumentVersionId: result.DocumentVersionId,
            Engine: result.Engine,
            Language: result.Language,
            TextContent: result.TextContent,
            Confidence: result.Confidence,
            CreatedAt: ToUtcOffset(result.CreatedAt),
            Status: (OcrStatus)(status ?? (short)OcrStatus.None)
        );
    }

    private async Task UpsertOcrResultAsync(
        Guid documentVersionId,
        string engine,
        string? language,
        string? textContent,
        decimal? confidence,
        CancellationToken ct)
    {
        // UNIQUE(document_version_id) => upsert via “find then update/add”
        var existing = await _db.OcrResults
            .FirstOrDefaultAsync(x => x.DocumentVersionId == documentVersionId, ct);

        if (existing is null)
        {
            var entity = new OcrResult
            {
                Id = Guid.NewGuid(),
                DocumentVersionId = documentVersionId,
                Engine = string.IsNullOrWhiteSpace(engine) ? null : engine.Trim(),
                Language = string.IsNullOrWhiteSpace(language) ? null : language.Trim(),
                TextContent = string.IsNullOrWhiteSpace(textContent) ? null : textContent,
                Confidence = confidence,
                CreatedAt = DateTime.UtcNow
            };

            _db.OcrResults.Add(entity);
        }
        else
        {
            existing.Engine = string.IsNullOrWhiteSpace(engine) ? existing.Engine : engine.Trim();
            existing.Language = string.IsNullOrWhiteSpace(language) ? existing.Language : language.Trim();
            existing.TextContent = string.IsNullOrWhiteSpace(textContent) ? null : textContent;
            existing.Confidence = confidence;
            existing.CreatedAt = DateTime.UtcNow;

            _db.OcrResults.Update(existing);
        }

        await _db.SaveChangesAsync(ct);
    }

    private Task SetOcrStatusAsync(Guid documentVersionId, OcrStatus status, CancellationToken ct)
    {
        // document_versions.ocr_status is smallint in DB => short in entity
        return _db.DocumentVersions
            .Where(x => x.Id == documentVersionId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.OcrStatus, (short)status),
                ct);
    }

    private static DateTimeOffset ToUtcOffset(DateTime dt)
    {
        var utc = dt.Kind == DateTimeKind.Utc ? dt : DateTime.SpecifyKind(dt, DateTimeKind.Utc);
        return new DateTimeOffset(utc);
    }
}
