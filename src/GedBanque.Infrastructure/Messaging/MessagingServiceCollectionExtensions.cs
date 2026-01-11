using GedBanque.Application.Abstractions.Messaging.EventBus;
using GedBanque.Application.Abstractions.Messaging.Outbox;
using GedBanque.Infrastructure.Messaging.Outbox.Processor;
using GedBanque.Infrastructure.Messaging.Outbox.Store;
using GedBanque.Infrastructure.Messaging.RabbitMq.Connections;
using GedBanque.Infrastructure.Messaging.RabbitMq.Publisher;
using GedBanque.Infrastructure.Options.RabbitMq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GedBanque.Infrastructure.Messaging;

public static class MessagingServiceCollectionExtensions
{
    public static IServiceCollection AddGedMessaging(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<RabbitMqOptions>(config.GetSection("RabbitMq"));
        services.Configure<OutboxProcessorOptions>(config.GetSection("Outbox"));

        services.AddSingleton<IRabbitMqConnectionProvider, RabbitMqConnectionProvider>();
        services.AddScoped<IOutboxStore, OutboxEfStore>();
        services.AddSingleton<IEventBus, RabbitMqEventBus>();

        services.AddHostedService<OutboxProcessor>();

        return services;
    }
}
