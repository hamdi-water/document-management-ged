namespace GedBanque.Infrastructure.Options.Postgres;

public sealed class PostgresOptions
{
    /// <summary>
    /// Connection string Postgres (format Npgsql).
    /// Exemple: Host=localhost;Port=5432;Database=gedbanque;Username=postgres;Password=postgres
    /// </summary>
    public string? ConnectionString { get; init; }

    /// <summary>
    /// Pooling DbContext (DbContextPool).
    /// </summary>
    public int PoolSize { get; init; } = 128;
}
