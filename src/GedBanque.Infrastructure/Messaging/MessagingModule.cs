using GedBanque.Application.Abstractions.Messaging.DistributedLock;
using GedBanque.Application.Abstractions.Messaging.EventBus;
using GedBanque.Application.Abstractions.Messaging.Outbox;
using GedBanque.Infrastructure.Messaging.DistributedLock;
using GedBanque.Infrastructure.Messaging.Outbox.Processor;
using GedBanque.Infrastructure.Messaging.Outbox.Store;
using GedBanque.Infrastructure.Messaging.RabbitMq.Connections;
using GedBanque.Infrastructure.Messaging.RabbitMq.Publisher;
using GedBanque.Infrastructure.Options.RabbitMq;
using Microsoft.Extensions.DependencyInjection;

namespace GedBanque.Infrastructure.Messaging;

public static class MessagingModule
{
    public static IServiceCollection AddMessaging(
        this IServiceCollection services,
        Action<RabbitMqOptions>? rabbitMq = null,
        Action<OutboxProcessorOptions>? outbox = null)
    {
        // Options
        services.AddOptions<RabbitMqOptions>();
        if (rabbitMq is not null) services.Configure(rabbitMq);

        services.AddOptions<OutboxProcessorOptions>();
        if (outbox is not null) services.Configure(outbox);

        // Outbox (EF + LINQ)
        services.AddScoped<IOutboxStore, OutboxEfStore>();

        // Processor (background)
        services.AddHostedService<OutboxProcessor>();

        // EventBus RabbitMQ
        services.AddSingleton<IRabbitMqConnectionProvider, RabbitMqConnectionProvider>();
        services.AddSingleton<IEventBus, RabbitMqEventBus>();

        // Lock (dev)
        services.AddSingleton<IDistributedLock, InMemoryDistributedLock>();

        return services;
    }
}
