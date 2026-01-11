using GedBanque.Application.Abstractions.ESignature;

namespace GedBanque.Infrastructure.ESignature;

public sealed class ESignatureProviderFactory : IESignatureProviderFactory
{
    private readonly IReadOnlyDictionary<string, IESignatureProvider> _providers;

    public ESignatureProviderFactory(IEnumerable<IESignatureProvider> providers)
    {
        _providers = providers.ToDictionary(
            p => p.ProviderName,
            p => p,
            StringComparer.OrdinalIgnoreCase);
    }

    public IESignatureProvider Get(string providerName)
    {
        if (string.IsNullOrWhiteSpace(providerName))
            throw new ArgumentException("providerName is required.", nameof(providerName));

        if (_providers.TryGetValue(providerName, out var p))
            return p;

        var available = string.Join(", ", _providers.Keys.OrderBy(x => x));
        throw new InvalidOperationException($"Unknown e-signature provider '{providerName}'. Available: {available}");
    }
}
