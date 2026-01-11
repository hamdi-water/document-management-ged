
namespace GedBanque.Infrastructure.Options.Integrations;

public sealed class ExistingGedOptions : IntegrationOptionsBase
{
    public string GetMetadataPath { get; set; } = "";
    public string UploadDocumentPath { get; set; } = "";
}
