
namespace GedBanque.Application.Abstractions.Messaging.DistributedLock;

public interface IDistributedLockHandle : IAsyncDisposable
{
    string Key { get; }
}

public interface IDistributedLock
{
    Task<IDistributedLockHandle?> TryAcquireAsync(string key, TimeSpan ttl, CancellationToken ct);
}
