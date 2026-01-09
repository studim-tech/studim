namespace Studim.Api.Common.Messaging;

public interface IEvent
{
    DateTime OccurredAt { get; }
}

public abstract record BaseEvent : IEvent
{
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}