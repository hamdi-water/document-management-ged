using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GedBanque.Infrastructure.Persistence.DbFirst;

public sealed class BankGradeDbContextFactory : IDesignTimeDbContextFactory<BankGradeDbContext>
{
    public BankGradeDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("GEDBANQUE_CONNECTION");
        if (string.IsNullOrWhiteSpace(cs))
            throw new InvalidOperationException("Missing env var GEDBANQUE_CONNECTION for design-time DbContext.");

        var optionsBuilder = new DbContextOptionsBuilder<BankGradeDbContext>();
        optionsBuilder.UseNpgsql(cs);

        return new BankGradeDbContext(optionsBuilder.Options);
    }
}
