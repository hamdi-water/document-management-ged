using GedBanque.Application.Features.ESignature.Dtos;

namespace GedBanque.Application.Abstractions.ESignature;

public interface IESignatureRequestStore
{
    Task<ESignatureRequestDto?> GetAsync(Guid id, CancellationToken ct);

    Task<ESignatureRequestDto?> FindLatestByExternalIdAsync(string externalId, CancellationToken ct);

    Task<IReadOnlyList<ESignatureRequestDto>> ListByLoanFileAsync(Guid loanFileId, CancellationToken ct);

    Task<IReadOnlyList<ESignatureRequestDto>> ListByStatusAsync(ESignatureRequestStatus status, int take, CancellationToken ct);

    Task<Guid> CreatePendingAsync(Guid loanFileId, string provider, string payloadJson, CancellationToken ct);

    Task MarkSentAsync(Guid id, string externalId, string payloadJson, CancellationToken ct);

    Task MarkCompletedAsync(Guid id, string payloadJson, DateTimeOffset? completedAt, CancellationToken ct);

    Task MarkFailedAsync(Guid id, string payloadJson, CancellationToken ct);

    Task UpdatePayloadAsync(Guid id, string payloadJson, CancellationToken ct);

    Task<bool> UpdateStatusByExternalIdAsync(
        string externalId,
        ESignatureRequestStatus status,
        string payloadJson,
        DateTimeOffset? completedAt,
        CancellationToken ct);
}
