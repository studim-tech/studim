namespace Studim.Api.Common.Configurations;

public class RabbitMqOptions
{
    public const string SectionName = "MessageBroker:RabbitMQ";
    
    public string ConnectionString { get; set; } = null!;
    public string ExchangeName { get; set; } = null!;
    
    /// <summary>
    /// Queues to declare on startup with their routing key patterns.
    /// Key: queue name, Value: routing key pattern (e.g., "email.#" for all email events)
    /// </summary>
    public Dictionary<string, string> Queues { get; set; } = new();
}