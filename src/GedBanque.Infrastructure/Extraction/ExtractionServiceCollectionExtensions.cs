using GedBanque.Application.Abstractions.Extraction;
using GedBanque.Infrastructure.Extraction.Dummy;
using GedBanque.Infrastructure.Options.Extraction;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GedBanque.Infrastructure.Extraction;

public static class ExtractionServiceCollectionExtensions
{
    public static IServiceCollection AddExtractionInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var opt = ExtractionOptionsResolver.Resolve(config);
        services.AddSingleton(opt);

        services.AddScoped<IExtractionStore, ExtractionStore>();

        // Engines
        services.AddSingleton<IExtractionEngine, DummyExtractionEngine>();
        services.AddSingleton<IExtractionEngineFactory, ExtractionEngineFactory>();

        return services;
    }
}
