using GedBanque.Application.Abstractions.Extraction;

namespace GedBanque.Infrastructure.Extraction;

public sealed class ExtractionEngineFactory : IExtractionEngineFactory
{
    private readonly IReadOnlyDictionary<string, IExtractionEngine> _engines;

    public ExtractionEngineFactory(IEnumerable<IExtractionEngine> engines)
    {
        _engines = engines.ToDictionary(
            e => e.EngineName,
            e => e,
            StringComparer.OrdinalIgnoreCase);
    }

    public IExtractionEngine Get(string engineName)
    {
        if (string.IsNullOrWhiteSpace(engineName))
            throw new ArgumentException("engineName is required.", nameof(engineName));

        if (_engines.TryGetValue(engineName, out var e))
            return e;

        var available = string.Join(", ", _engines.Keys.OrderBy(x => x));
        throw new InvalidOperationException($"Unknown extraction engine '{engineName}'. Available: {available}");
    }
}
