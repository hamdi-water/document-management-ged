
namespace GedBanque.Infrastructure.Options.Integrations;

public abstract class IntegrationOptionsBase
{
    public string BaseUrl { get; set; } = "";     
    public int TimeoutSeconds { get; set; } = 30;

    // Auth: tu choisiras (API KEY / Bearer)
    public string? ApiKeyHeaderName { get; set; } 
    public string? ApiKey { get; set; }

    public string? BearerToken { get; set; }

}
