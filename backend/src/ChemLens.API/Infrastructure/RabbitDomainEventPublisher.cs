using System.Text;
using System.Text.Json;
using ChemLens.BLL.Infrastructure;
using RabbitMQ.Client;

namespace ChemLens.API.Infrastructure;

public sealed class RabbitDomainEventPublisher : IDomainEventPublisher, IDisposable
{
    private readonly IConnection? _connection;
    private readonly IModel? _channel;

    public RabbitDomainEventPublisher(IConfiguration configuration)
    {
        var host = configuration["RabbitMQ:HostName"];
        var enabled = !string.IsNullOrWhiteSpace(host);
        if (!enabled)
            return;

        try
        {
            var factory = new ConnectionFactory
            {
                HostName = host!,
                Port = configuration.GetValue("RabbitMQ:Port", 5672),
                VirtualHost = configuration["RabbitMQ:VirtualHost"] ?? "/",
                UserName = configuration["RabbitMQ:UserName"] ?? "guest",
                Password = configuration["RabbitMQ:Password"] ?? "guest"
            };
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            _channel.ExchangeDeclare("chemlens.events", ExchangeType.Topic, durable: true);
        }
        catch
        {
            _connection = null;
            _channel = null;
        }
    }

    public Task PublishAsync<TEvent>(
        TEvent eventPayload,
        CancellationToken cancellationToken = default) where TEvent : class
    {
        if (_channel is null)
            return Task.CompletedTask;

        var routingKey = typeof(TEvent).Name;
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(eventPayload));
        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.ContentType = "application/json";

        _channel.BasicPublish(
            exchange: "chemlens.events",
            routingKey: routingKey,
            mandatory: false,
            basicProperties: properties,
            body: body);

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}
