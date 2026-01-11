namespace GedBanque.Infrastructure.Messaging.Outbox.Processor;

public sealed class OutboxProcessorOptions
{
    public int BatchSize { get; set; } = 50;
    public int PollIntervalMs { get; set; } = 1500;
    public int RetryDelaySeconds { get; set; } = 10;
}
