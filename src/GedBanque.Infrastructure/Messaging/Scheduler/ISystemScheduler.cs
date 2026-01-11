namespace GedBanque.Infrastructure.Messaging.Scheduler;


public interface ISystemScheduler
{
    Task ScheduleOnceAsync(string key, DateTimeOffset runAtUtc, CancellationToken ct);
}
