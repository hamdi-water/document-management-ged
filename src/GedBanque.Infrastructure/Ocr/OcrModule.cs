using GedBanque.Application.Abstractions.Ocr;
using GedBanque.Infrastructure.Ocr.Engines;
using GedBanque.Infrastructure.Options.Ocr;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GedBanque.Infrastructure.Ocr;

public static class OcrModule
{
    public static IServiceCollection AddOcr(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<OcrOptions>(config.GetSection("Ocr"));

        // Engines
        services.AddSingleton<IOcrEngine, DummyOcrEngine>();

        // Service
        services.AddScoped<IOcrService, OcrService>();

        return services;
    }
}
