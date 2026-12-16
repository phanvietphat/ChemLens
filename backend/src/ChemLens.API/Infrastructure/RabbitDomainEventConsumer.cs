using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ChemLens.API.Infrastructure;

public sealed class RabbitDomainEventConsumer : BackgroundService
{
    private readonly ILogger<RabbitDomainEventConsumer> _logger;
    private readonly IConfiguration _configuration;

    public RabbitDomainEventConsumer(
        ILogger<RabbitDomainEventConsumer> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var host = _configuration["RabbitMQ:HostName"];
        if (string.IsNullOrWhiteSpace(host))
            return Task.CompletedTask;

        try
        {
            var factory = new ConnectionFactory
            {
                HostName = host,
                Port = _configuration.GetValue("RabbitMQ:Port", 5672),
                VirtualHost = _configuration["RabbitMQ:VirtualHost"] ?? "/",
                UserName = _configuration["RabbitMQ:UserName"] ?? "guest",
                Password = _configuration["RabbitMQ:Password"] ?? "guest"
            };
            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();
            channel.ExchangeDeclare("chemlens.events", ExchangeType.Topic, durable: true);
            channel.QueueDeclare("chemlens.events.api", durable: true, exclusive: false, autoDelete: false);
            channel.QueueBind("chemlens.events.api", "chemlens.events", "#");
            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += (_, args) =>
            {
                channel.BasicAck(args.DeliveryTag, multiple: false);
            };
            channel.BasicConsume("chemlens.events.api", autoAck: false, consumer);
            stoppingToken.Register(() =>
            {
                channel.Dispose();
                connection.Dispose();
            });
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "RabbitMQ consumer unavailable; continuing in fallback mode.");
        }

        return Task.CompletedTask;
    }
}
