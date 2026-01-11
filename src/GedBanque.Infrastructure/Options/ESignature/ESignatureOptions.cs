namespace GedBanque.Infrastructure.Options.ESignature;

public sealed class ESignatureOptions
{
    public string Provider { get; init; } = "Dummy";
    public string? BaseUrl { get; init; }
    public string? ApiKey { get; init; }
    public string? WebhookSecret { get; init; }
    public int TimeoutSeconds { get; init; } = 30;
    public int MaxRetries { get; init; } = 3;
}
