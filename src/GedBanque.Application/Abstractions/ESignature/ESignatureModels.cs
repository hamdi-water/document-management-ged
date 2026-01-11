namespace GedBanque.Application.Abstractions.ESignature;

public enum ESignatureRequestStatus : short
{
    Pending = 0,
    Sent = 1,
    Completed = 2,
    Failed = 3
}

public sealed record ESignatureEnvelope(
    Guid LoanFileId,
    string Subject,
    IReadOnlyList<ESignatureSigner> Signers,
    IReadOnlyList<ESignatureDocument> Documents,
    string? CallbackUrl = null,
    string? MetadataJson = null
);

public sealed record ESignatureSigner(
    string FullName,
    string? Email,
    string? Phone,
    int Order = 1
);

public sealed record ESignatureDocument(
    string FileName,
    string MimeType,
    byte[] Content
);

public sealed record SendSignatureResult(
    bool Success,
    string Provider,
    string? ExternalId = null,
    string? ProviderPayloadJson = null,
    string? Error = null
);

public sealed record ProviderStatusResult(
    bool Success,
    ESignatureRequestStatus Status,
    string? ProviderPayloadJson = null,
    string? Error = null
);
