namespace Studim.Api.Common.Messaging;

public interface IEventPublisher
{
    /// <summary>
    /// Publishes an event to the message bus
    /// </summary>
    Task PublishAsync<T>(T @event, CancellationToken ct) where T : IEvent;
}
