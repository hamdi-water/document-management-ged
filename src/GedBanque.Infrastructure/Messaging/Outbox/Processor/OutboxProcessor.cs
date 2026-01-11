using GedBanque.Application.Abstractions.Messaging.EventBus;
using GedBanque.Application.Abstractions.Messaging.Outbox;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GedBanque.Infrastructure.Messaging.Outbox.Processor;

public sealed class OutboxProcessor : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<OutboxProcessorOptions> _options;
    private readonly ILogger<OutboxProcessor> _logger;

    public OutboxProcessor(
        IServiceScopeFactory scopeFactory,
        IOptions<OutboxProcessorOptions> options,
        ILogger<OutboxProcessor> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var opt = _options.Value;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var store = scope.ServiceProvider.GetRequiredService<IOutboxStore>();
                var bus = scope.ServiceProvider.GetRequiredService<IEventBus>();

                var due = await store.GetDueAsync(opt.BatchSize, stoppingToken);

                foreach (var msg in due)
                {
                    if (stoppingToken.IsCancellationRequested) break;

                    if (!await store.TryMarkProcessingAsync(msg.Id, stoppingToken))
                        continue;

                    try
                    {
                        await bus.PublishAsync(msg.MessageType, msg.PayloadJson, msg.HeadersJson, stoppingToken);
                        await store.MarkDoneAsync(msg.Id, stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Outbox publish failed for {Id} type={Type}", msg.Id, msg.MessageType);

                        await store.MarkFailedOrRetryAsync(
                            msg.Id,
                            ex.Message,
                            TimeSpan.FromSeconds(opt.RetryDelaySeconds),
                            stoppingToken);
                    }
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OutboxProcessor loop error");
            }

            await Task.Delay(opt.PollIntervalMs, stoppingToken);
        }
    }
}
