namespace GedBanque.Infrastructure.Options.RabbitMq;

public sealed class RabbitMqOptions
{
    public bool Enabled { get; set; } = true;

    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string Username { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";

    public string ExchangeName { get; set; } = "ged.events";
    public string ExchangeType { get; set; } = "topic";
    public bool ExchangeDurable { get; set; } = true;

    public string RoutingKeyPrefix { get; set; } = "";
}
