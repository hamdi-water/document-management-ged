using GedBanque.Application.Features.Extraction.Dtos;

namespace GedBanque.Application.Abstractions.Extraction;

public interface IExtractionStore
{
    Task<ExtractionResultDto?> GetRunAsync(Guid runId, CancellationToken ct);

    Task<ExtractionResultDto?> GetLatestRunByVersionAsync(Guid documentVersionId, CancellationToken ct);

    Task<IReadOnlyList<ExtractionResultDto>> ListRunsByVersionAsync(Guid documentVersionId, int take, CancellationToken ct);

    Task<Guid> CreateRunAsync(Guid documentVersionId, string extractorVersion, string? payloadJson, CancellationToken ct);

    Task SetStatusAsync(Guid runId, ExtractionStatus status, string? payloadJson, CancellationToken ct);

    Task AddFieldsAsync(Guid runId, IReadOnlyList<ExtractedFieldDto> fields, CancellationToken ct);

    Task UpsertFieldAsync(Guid runId, ExtractedFieldDto field, CancellationToken ct);

    Task<IReadOnlyList<ExtractedFieldDto>> ListFieldsAsync(Guid runId, CancellationToken ct);
}
