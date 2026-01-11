
using GedBanque.Application.Abstractions.Ingest;
using GedBanque.Application.Abstractions.Ingest.BatchZip;
using GedBanque.Application.Abstractions.Ingest.Email;
using GedBanque.Application.Abstractions.Ingest.Scanning;
using GedBanque.Infrastructure.Ingest.BatchZip;
using GedBanque.Infrastructure.Ingest.Email;
using GedBanque.Infrastructure.Ingest.Scanning;
using GedBanque.Infrastructure.Ingest.Stores;
using Microsoft.Extensions.DependencyInjection;

namespace GedBanque.Infrastructure.Ingest;

public static class IngestModule
{
    public static IServiceCollection AddIngest(this IServiceCollection services)
    {
        services.AddScoped<IIngestJobStore, IngestJobStore>();
        services.AddScoped<IIngestItemStore, IngestItemStore>();

        services.AddScoped<IEmailMessageStore, EmailMessageStore>();
        services.AddScoped<IZipArchiveStore, ZipArchiveStore>();
        services.AddScoped<IScanSessionStore, ScanSessionStore>();

        services.AddScoped<EmailIngestOrchestrator>();
        services.AddScoped<ZipIngestOrchestrator>();
        services.AddScoped<ScanIngestOrchestrator>();

        return services;
    }
}
