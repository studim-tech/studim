namespace Studim.Api.Common.Messaging.Events;

/// <summary>
/// Event for sending email notifications
/// </summary>
/// <param name="Email"></param>
/// <param name="Type"></param>
/// <param name="Data"></param>
public record EmailNotificationEvent(
    string Email,
    string Type,
    DateTime OccurredAt,
    Dictionary<string, string> Data) : IEvent;