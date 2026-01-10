namespace Studim.Api.Common.Messaging.Events;

/// <summary>
/// Event triggered when a document is successfully uploaded
/// </summary>
/// <param name="TenantId"></param>
/// <param name="BlobUri"></param>
/// <param name="DocumentId"></param>
/// <param name="OccurredAt"></param>
public record DocumentUploadedEvent(
    string BlobUri,
    long DocumentId,
    
    string TenantId,
    DateTime OccurredAt
) : IEvent;