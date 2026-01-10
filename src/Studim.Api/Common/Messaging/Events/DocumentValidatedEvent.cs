namespace Studim.Api.Common.Messaging.Events;

/// <summary>
/// Event triggered when a document has been validated
/// </summary>
/// <param name="DocumentId"></param>
/// <param name="TenantId"></param>
/// <param name="OccurredAt"></param>
/// <param name="ValidationResults"></param>
public record DocumentValidatedEvent(
    long DocumentId,
    Dictionary<string,string> ValidationResults,
    bool IsValid,
    string TenantId,
    DateTime OccurredAt
) : IEvent;