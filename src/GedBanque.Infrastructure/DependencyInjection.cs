using GedBanque.Infrastructure.Options.Postgres;
using GedBanque.Infrastructure.Persistence.DbFirst;
using GedBanque.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GedBanque.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        // -----------------------------
        // Interceptors
        // -----------------------------
        services.AddSingleton<UpdateTimestampsInterceptor>();

        // -----------------------------
        // Connection string resolution
        // -----------------------------
        // Priority:
        // 1) ConnectionStrings:Postgres
        // 2) Postgres:ConnectionString
        // 3) env GEDBANQUE_CONNECTION
        var cs = PostgresConnectionStringResolver.Resolve(config);

        // -----------------------------
        // Pool size (no Binder needed)
        // -----------------------------
        var poolSize = 128;
        var poolSizeRaw = config["Postgres:PoolSize"];
        if (int.TryParse(poolSizeRaw, out var parsed))
            poolSize = parsed;

        poolSize = Math.Clamp(poolSize, 16, 1024);

        // -----------------------------
        // DbContext (DB-first)
        // -----------------------------
        services.AddDbContextPool<BankGradeDbContext>((sp, opt) =>
        {
            opt.UseNpgsql(cs, npgsql =>
            {
                // Matches your reset script (history table in public schema)
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "public");
            });

            opt.AddInterceptors(sp.GetRequiredService<UpdateTimestampsInterceptor>());

            // Dev-friendly (disable in prod if needed)
            opt.EnableDetailedErrors();
            opt.EnableSensitiveDataLogging();
        }, poolSize);

        return services;
    }
}
