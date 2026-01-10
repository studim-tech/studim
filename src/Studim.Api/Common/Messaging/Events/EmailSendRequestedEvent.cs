namespace Studim.Api.Common.Messaging.Events;

/// <summary>
/// Event triggered when an email send is requested
/// </summary>
/// <param name="OccurredAt"></param>
/// <param name="TenantId"></param>
/// <param name="Email"></param>
/// <param name="Type"></param>
/// <param name="Data"></param>
public record EmailSendRequestedEvent(
    string Email,
    string Type,
    string TenantId,
    DateTime OccurredAt,
    Dictionary<string, string> Data
) : IEvent;