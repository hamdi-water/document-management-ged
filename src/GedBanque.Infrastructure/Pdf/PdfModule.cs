using GedBanque.Application.Abstractions.Pdf;
using GedBanque.Infrastructure.Options.Pdf;
using GedBanque.Infrastructure.Pdf.Engines;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GedBanque.Infrastructure.Pdf;

public static class PdfModule
{
    public static IServiceCollection AddPdf(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<PdfOptions>(config.GetSection("Pdf"));

        // Engines
        services.AddSingleton<IPdfTextExtractor, DummyPdfTextExtractor>();

        services.AddSingleton<IPdfTextExtractor, PdfPigTextExtractor>();

        // Service
        services.AddScoped<IPdfService, PdfService>();

        return services;
    }
}
