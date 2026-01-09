using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using Studim.Api.Common.Configurations;
using Studim.Api.Common.Messaging;

namespace Studim.Api.Infrastructure;

public sealed class RabbitMqPublisher : IEventPublisher, IDisposable
{
    private readonly ILogger<RabbitMqPublisher> _logger;
    private readonly RabbitMqOptions _options;
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly object _lock = new();
    private bool _disposed;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public RabbitMqPublisher(
        ILogger<RabbitMqPublisher> logger,
        IOptions<RabbitMqOptions> options)
    {
        _logger = logger;
        _options = options.Value;

        var factory = new ConnectionFactory
        {
            Uri = new Uri(_options.ConnectionString),
            DispatchConsumersAsync = true,
            AutomaticRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare(
            exchange: _options.ExchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false);
        _channel.ExchangeDeclare(
            exchange: $"{_options.ExchangeName}.dlx",
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false);

        foreach (var (queueName, routingKey) in _options.Queues)
        {
            var args = new Dictionary<string, object>
            {
                ["x-dead-letter-exchange"] = $"{_options.ExchangeName}.dlx",
                ["x-dead-letter-routing-key"] = $"{routingKey}.dead"
            };
            _channel.QueueDeclare(
                queue: queueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: args);
            _channel.QueueBind(
                queue: queueName,
                exchange: _options.ExchangeName,
                routingKey: routingKey);
            _channel.QueueDeclare(
                queue: $"{queueName}.dlq",
                durable: true,
                exclusive: false,
                autoDelete: false);
            _channel.QueueBind(
                queue: $"{queueName}.dlq",
                exchange: $"{_options.ExchangeName}.dlx",
                routingKey: $"{routingKey}.dead");
            _logger.LogInformation(
                "Declared queue {Queue} with routing key {RoutingKey}",
                queueName, routingKey);
        }
        _logger.LogInformation(
            "RabbitMQ publisher initialized. Exchange: {Exchange}", 
            _options.ExchangeName);
    }

    public Task PublishAsync<T>(T @event, CancellationToken ct) where T : IEvent
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var runtimeType = @event.GetType();
        var eventType = runtimeType.Name;
        var routingKey = GetRoutingKey(eventType);
        var body = JsonSerializer.SerializeToUtf8Bytes(@event, runtimeType, JsonOptions);

        lock (_lock)
        {
            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.ContentType = "application/json";
            properties.Type = eventType;
            properties.MessageId = Guid.NewGuid().ToString();
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

            _channel.BasicPublish(
                exchange: _options.ExchangeName,
                routingKey: routingKey,
                basicProperties: properties,
                body: body);
        }

        _logger.LogDebug(
            "Published event {EventType} with routing key {RoutingKey}",
            eventType, routingKey);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Generates routing key from event type name.
    /// Example: EmailNotificationEvent -> email.notification
    /// </summary>
    private static string GetRoutingKey(string eventType)
    {
        // Remove "Event" suffix and convert to dot notation
        var name = eventType.EndsWith("Event", StringComparison.Ordinal)
            ? eventType[..^5]
            : eventType;

        var result = new StringBuilder();
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (char.IsUpper(c) && i > 0)
            {
                result.Append('.');
            }
            result.Append(char.ToLowerInvariant(c));
        }

        return result.ToString();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _channel.Close();
        _channel.Dispose();
        _connection.Close();
        _connection.Dispose();

        _logger.LogInformation("RabbitMQ publisher disposed");
    }
}
