using GedBanque.Application.Abstractions.Persistence.UnitOfWork;
using GedBanque.Infrastructure.Persistence;

namespace GedBanque.Infrastructure.Persistence.Transactions;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;

    public UnitOfWork(AppDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _db.SaveChangesAsync(cancellationToken);
}
