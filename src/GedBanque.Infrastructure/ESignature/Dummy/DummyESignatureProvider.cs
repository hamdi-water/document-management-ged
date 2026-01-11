using GedBanque.Application.Abstractions.ESignature;

namespace GedBanque.Infrastructure.ESignature.Dummy;

public sealed class DummyESignatureProvider : IESignatureProvider
{
    public string ProviderName => "Dummy";

    public Task<SendSignatureResult> SendAsync(ESignatureEnvelope envelope, CancellationToken ct)
    {
        var externalId = $"dummy-{Guid.NewGuid():N}";

        var payload = ESignatureJson.Serialize(new
        {
            provider = ProviderName,
            externalId,
            loanFileId = envelope.LoanFileId,
            subject = envelope.Subject,
            signers = envelope.Signers,
            documents = envelope.Documents.Select(d => new { d.FileName, d.MimeType, size = d.Content.Length }),
            createdAtUtc = DateTimeOffset.UtcNow
        });

        return Task.FromResult(new SendSignatureResult(
            Success: true,
            Provider: ProviderName,
            ExternalId: externalId,
            ProviderPayloadJson: payload
        ));
    }

    public Task<ProviderStatusResult> GetStatusAsync(string externalId, CancellationToken ct)
    {
        var payload = ESignatureJson.Serialize(new
        {
            provider = ProviderName,
            externalId,
            status = "Sent",
            checkedAtUtc = DateTimeOffset.UtcNow
        });

        return Task.FromResult(new ProviderStatusResult(
            Success: true,
            Status: ESignatureRequestStatus.Sent,
            ProviderPayloadJson: payload
        ));
    }
}
