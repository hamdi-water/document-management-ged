using Microsoft.Extensions.Configuration;

namespace GedBanque.Infrastructure.Options.Postgres;

internal static class PostgresConnectionStringResolver
{
    /// <summary>
    /// Ordre de résolution:
    /// 1) ConnectionStrings:Postgres
    /// 2) Options.Postgres:ConnectionString
    /// 3) env GEDBANQUE_CONNECTION (ton script la définit)
    /// </summary>
    public static string Resolve(IConfiguration config)
    {
        var cs =
            config.GetConnectionString("Postgres")
            ?? config["Postgres:ConnectionString"]
            ?? Environment.GetEnvironmentVariable("GEDBANQUE_CONNECTION");

        if (string.IsNullOrWhiteSpace(cs))
        {
            throw new InvalidOperationException(
                "Missing Postgres connection string. " +
                "Set ConnectionStrings:Postgres OR Postgres:ConnectionString OR env GEDBANQUE_CONNECTION.");
        }

        return cs;
    }
}
