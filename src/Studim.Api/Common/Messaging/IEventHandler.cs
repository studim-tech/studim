namespace Studim.Api.Common.Messaging;

public interface IEventHandler<in T> where T : IEvent
{
    /// <summary>
    /// Handles the given event
    /// </summary>
    Task HandleAsync(T @event);
}
