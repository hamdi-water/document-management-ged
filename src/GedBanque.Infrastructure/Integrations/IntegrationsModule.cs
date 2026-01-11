
using GedBanque.Application.Abstractions.Integrations.AML;
using GedBanque.Application.Abstractions.Integrations.CRM;
using GedBanque.Application.Abstractions.Integrations.CoreBanking;
using GedBanque.Application.Abstractions.Integrations.ExistingGED;
using GedBanque.Infrastructure.Integrations.AML;
using GedBanque.Infrastructure.Integrations.CRM;
using GedBanque.Infrastructure.Integrations.CoreBanking;
using GedBanque.Infrastructure.Integrations.ExistingGED;
using GedBanque.Infrastructure.Options.Integrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace GedBanque.Infrastructure.Integrations;

public static class IntegrationsModule
{
    public static IServiceCollection AddIntegrations(
        this IServiceCollection services,
        Action<CoreBankingOptions>? coreBanking = null,
        Action<CrmOptions>? crm = null,
        Action<AmlOptions>? aml = null,
        Action<ExistingGedOptions>? existingGed = null)
    {
        if (coreBanking is not null) services.Configure(coreBanking);
        if (crm is not null) services.Configure(crm);
        if (aml is not null) services.Configure(aml);
        if (existingGed is not null) services.Configure(existingGed);

        // Typed HttpClients (BaseAddress + Timeout configurés depuis options)
        services.AddHttpClient<CoreBankingHttpClient>((sp, http) =>
        {
            var opt = sp.GetRequiredService<IOptions<CoreBankingOptions>>().Value;
            ConfigureHttp(http, opt);
        });
        services.AddScoped<ICoreBankingClient>(sp => sp.GetRequiredService<CoreBankingHttpClient>());

        services.AddHttpClient<CrmHttpClient>((sp, http) =>
        {
            var opt = sp.GetRequiredService<IOptions<CrmOptions>>().Value;
            ConfigureHttp(http, opt);
        });
        services.AddScoped<ICrmClient>(sp => sp.GetRequiredService<CrmHttpClient>());

        services.AddHttpClient<AmlHttpClient>((sp, http) =>
        {
            var opt = sp.GetRequiredService<IOptions<AmlOptions>>().Value;
            ConfigureHttp(http, opt);
        });
        services.AddScoped<IAmlClient>(sp => sp.GetRequiredService<AmlHttpClient>());

        services.AddHttpClient<ExistingGedHttpClient>((sp, http) =>
        {
            var opt = sp.GetRequiredService<IOptions<ExistingGedOptions>>().Value;
            ConfigureHttp(http, opt);
        });
        services.AddScoped<IExistingGedClient>(sp => sp.GetRequiredService<ExistingGedHttpClient>());

        return services;
    }

    private static void ConfigureHttp(HttpClient http, IntegrationOptionsBase opt)
    {
        if (!string.IsNullOrWhiteSpace(opt.BaseUrl))
            http.BaseAddress = new Uri(opt.BaseUrl, UriKind.Absolute);

        http.Timeout = TimeSpan.FromSeconds(Math.Clamp(opt.TimeoutSeconds, 5, 180));
    }
}
