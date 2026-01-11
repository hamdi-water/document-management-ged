using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace GedBanque.Infrastructure.Persistence.Interceptors;

public sealed class UpdateTimestampsInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        Touch(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Touch(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void Touch(DbContext? db)
    {
        if (db is null) return;

        var now = DateTimeOffset.UtcNow;

        foreach (var entry in db.ChangeTracker.Entries())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified))
                continue;

            // updated_at => UpdatedAt
            TrySet(entry, "UpdatedAt", now);

            // created_at => CreatedAt uniquement à l'ajout
            if (entry.State == EntityState.Added)
                TrySet(entry, "CreatedAt", now);
        }
    }

    private static void TrySet(EntityEntry entry, string propertyName, object value)
    {
        var prop = entry.Metadata.FindProperty(propertyName);
        if (prop is null) return;

        // Ignore si shadow property, EF gère
        if (prop.PropertyInfo is null) return;

        // Compat DateTimeOffset / DateTime
        if (prop.ClrType == typeof(DateTimeOffset))
        {
            entry.Property(propertyName).CurrentValue = (DateTimeOffset)value;
        }
        else if (prop.ClrType == typeof(DateTime))
        {
            entry.Property(propertyName).CurrentValue = ((DateTimeOffset)value).UtcDateTime;
        }
    }
}
