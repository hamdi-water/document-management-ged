
namespace GedBanque.Infrastructure.Options.Integrations;

public sealed class CoreBankingOptions : IntegrationOptionsBase
{
    public string GetCustomerByCifPath { get; set; } = "";
    public string GetAccountsByCifPath { get; set; } = "";
    public string CreateLoanApplicationPath { get; set; } = "";
}
