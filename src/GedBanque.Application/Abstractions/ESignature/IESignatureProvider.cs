namespace GedBanque.Application.Abstractions.ESignature;

public interface IESignatureProvider
{
    string ProviderName { get; }

    Task<SendSignatureResult> SendAsync(ESignatureEnvelope envelope, CancellationToken ct);

    Task<ProviderStatusResult> GetStatusAsync(string externalId, CancellationToken ct);
}
