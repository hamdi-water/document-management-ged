
using System.Collections.Concurrent;
using GedBanque.Application.Abstractions.Messaging.DistributedLock;

namespace GedBanque.Infrastructure.Messaging.DistributedLock;

public sealed class InMemoryDistributedLock : IDistributedLock
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> Locks = new();

    public async Task<IDistributedLockHandle?> TryAcquireAsync(string key, TimeSpan ttl, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("key is required.", nameof(key));

        var sem = Locks.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));

        // timeout = ttl (best effort)
        var acquired = await sem.WaitAsync(ttl, ct);
        if (!acquired) return null;

        return new Handle(key, sem);
    }

    private sealed class Handle : IDistributedLockHandle
    {
        private readonly SemaphoreSlim _sem;
        public string Key { get; }

        public Handle(string key, SemaphoreSlim sem)
        {
            Key = key;
            _sem = sem;
        }

        public ValueTask DisposeAsync()
        {
            _sem.Release();
            return ValueTask.CompletedTask;
        }
    }
}
