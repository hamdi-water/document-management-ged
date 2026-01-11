using GedBanque.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var cs =
    Environment.GetEnvironmentVariable("ConnectionStrings__Postgres")
    ?? Environment.GetEnvironmentVariable("Postgres__ConnectionString")
    ?? "Host=localhost;Port=5432;Database=gedbanque;Username=postgres;Password=postgres";

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseNpgsql(cs, npgsql => npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName))
    .Options;

using var db = new AppDbContext(options);

Console.WriteLine("Applying migrations...");
await db.Database.MigrateAsync();
Console.WriteLine("Done.");
