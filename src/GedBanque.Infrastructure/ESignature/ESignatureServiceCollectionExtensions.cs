using GedBanque.Application.Abstractions.ESignature;
using GedBanque.Infrastructure.ESignature.Dummy;
using GedBanque.Infrastructure.Options.ESignature;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GedBanque.Infrastructure.ESignature;

public static class ESignatureServiceCollectionExtensions
{
    public static IServiceCollection AddESignatureInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var opt = ESignatureOptionsResolver.Resolve(config);
        services.AddSingleton(opt);

        services.AddScoped<IESignatureRequestStore, ESignatureRequestStore>();

        // Providers
        services.AddSingleton<IESignatureProvider, DummyESignatureProvider>();
        services.AddSingleton<IESignatureProviderFactory, ESignatureProviderFactory>();

        return services;
    }
}
