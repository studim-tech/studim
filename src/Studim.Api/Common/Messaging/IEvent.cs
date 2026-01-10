namespace Studim.Api.Common.Messaging;

public interface IEvent
{
    string TenantId { get; init; }
    DateTime OccurredAt { get; }
}

public abstract record BaseEvent : IEvent
{
    public required string TenantId { get; init; }

    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}