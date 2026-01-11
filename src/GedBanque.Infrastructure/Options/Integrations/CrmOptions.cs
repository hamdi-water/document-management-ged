
namespace GedBanque.Infrastructure.Options.Integrations;

public sealed class CrmOptions : IntegrationOptionsBase
{
    public string UpsertCustomerPath { get; set; } = "";
}
