using Microsoft.Extensions.Logging;

namespace GedBanque.Infrastructure.Messaging.Scheduler;

public sealed class NoOpSystemScheduler : ISystemScheduler
{
    private readonly ILogger<NoOpSystemScheduler> _logger;
    public NoOpSystemScheduler(ILogger<NoOpSystemScheduler> logger) => _logger = logger;

    public Task ScheduleOnceAsync(string key, DateTimeOffset runAtUtc, CancellationToken ct)
    {
        _logger.LogInformation("NoOpScheduler: ignoring schedule {Key} at {RunAtUtc}", key, runAtUtc);
        return Task.CompletedTask;
    }
}
