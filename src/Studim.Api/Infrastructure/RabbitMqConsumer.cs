using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Studim.Api.Common.Configurations;
using Studim.Api.Common.Messaging;

namespace Studim.Api.Infrastructure;

public sealed class RabbitMqConsumer<T> : BackgroundService, IDisposable
    where T : IEvent
{
    private readonly ILogger<RabbitMqConsumer<T>> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly RabbitMqOptions _options;
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly string _queueName;
    private readonly string _routingKey;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public RabbitMqConsumer(
        ILogger<RabbitMqConsumer<T>> logger,
        IServiceScopeFactory scopeFactory,
        IOptions<RabbitMqOptions> options)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _options = options.Value;

        var eventType = typeof(T).Name;
        _routingKey = GetRoutingKey(eventType);
        _queueName = $"studim.{_routingKey}";

        var factory = new ConnectionFactory
        {
            Uri = new Uri(_options.ConnectionString),
            DispatchConsumersAsync = true,
            AutomaticRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        // Declare exchange
        _channel.ExchangeDeclare(
            exchange: _options.ExchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false);

        var args = new Dictionary<string, object>
        {
            ["x-dead-letter-exchange"] = $"{_options.ExchangeName}.dlx",
            ["x-dead-letter-routing-key"] = $"{_routingKey}.dead"
        };

        _channel.QueueDeclare(
            queue: _queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: args);

        _channel.QueueBind(
            queue: _queueName,
            exchange: _options.ExchangeName,
            routingKey: _routingKey);

        _channel.BasicQos(prefetchSize: 0, prefetchCount: 10, global: false);
        _logger.LogInformation(
            "RabbitMQ consumer initialized for {EventType}. Queue: {Queue}, RoutingKey: {RoutingKey}",
            eventType, _queueName, _routingKey);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.Register(() =>
            _logger.LogInformation("RabbitMQ consumer for {Queue} is stopping", _queueName));

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += async (_, ea) =>
        {
            var messageId = ea.BasicProperties.MessageId ?? "unknown";
            using var logScope = _logger.BeginScope(
                new Dictionary<string, object>
                {
                    ["MessageId"] = messageId,
                    ["RoutingKey"] = ea.RoutingKey
                });
            try
            {
                var body = Encoding.UTF8.GetString(ea.Body.Span);
                var @event = JsonSerializer.Deserialize<T>(body, JsonOptions);
                if (@event is null)
                {
                    _logger.LogError("Failed to deserialize message to {EventType}", typeof(T).Name);

                    _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: false);
                    return;
                }

                using var scope = _scopeFactory.CreateScope();
                var handler = scope.ServiceProvider.GetRequiredService<IEventHandler<T>>();
                
                await handler.HandleAsync(@event);

                _channel.BasicAck(ea.DeliveryTag, multiple: false);
                _logger.LogDebug("Successfully processed message");
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "JSON deserialization failed");
                _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process message");
                var retryCount = GetRetryCount(ea.BasicProperties);
                if (retryCount < 3)
                {
                    _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: true);
                }
                else
                {
                    _logger.LogWarning("Max retries exceeded, sending to DLX");
                    _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: false);
                }
            }
        };

        _channel.BasicConsume(
            queue: _queueName,
            autoAck: false,
            consumer: consumer);

        _logger.LogInformation("Started consuming from queue {Queue}", _queueName);

        return Task.CompletedTask;
    }

    private static int GetRetryCount(IBasicProperties properties)
    {
        if (properties.Headers?.TryGetValue("x-retry-count", out var value) == true)
        {
            return Convert.ToInt32(value);
        }
        return 0;
    }

    /// <summary>
    /// Generates routing key from event type name.
    /// Exaample: EmailNotificationEvent -> email.notification
    /// </summary>
    private static string GetRoutingKey(string eventType)
    {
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

    public override void Dispose()
    {
        _channel.Close();
        _channel.Dispose();
        _connection.Close();
        _connection.Dispose();
        
        base.Dispose();
        
        _logger.LogInformation("RabbitMQ consumer for {Queue} disposed", _queueName);
    }
}
