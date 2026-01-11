using GedBanque.Application.Abstractions.ESignature;

namespace GedBanque.Application.Features.ESignature.Dtos;

public sealed record ESignatureRequestDto(
    Guid Id,
    Guid LoanFileId,
    string Provider,
    string? ExternalId,
    ESignatureRequestStatus Status,
    DateTimeOffset RequestedAt,
    DateTimeOffset? CompletedAt,
    string PayloadJson
)
{
    public bool IsTerminal => Status is ESignatureRequestStatus.Completed or ESignatureRequestStatus.Failed;
}
