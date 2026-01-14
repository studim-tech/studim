using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Studim.Api.Common.Messaging;

namespace Studim.Api.Domain;

public enum OutboxMessageState
{
    /// <summary>
    /// Message to be processed in the same process as the main application.
    /// </summary>
    InProcess = 1,
    
    /// <summary>
    /// Message to be processed by an external system.
    /// </summary>
    Processed,
    
    /// <summary>
    /// Message processing failed.
    /// </summary>
    Failed
}

public class OutboxMessage
{
    public static class RoutingKeys
    {
        // In future debezium can map by type of outbox message. But for now it like so
        public const string DocumentsUploaded = "document.uploaded";
        public const string EmailSendRequested = "email.notification";
    }

    public Guid Id { get; init; }
    
    [Required]
    public OutboxMessageState State { get; private set; }
    
    [Required]
    [MaxLength(2000)]
    public string Content { get; private init; } = null!;
    
    [Required]
    [MaxLength(255)]
    public string Type { get; private init; } = null!;

    [Required]
    [MaxLength(255)]
    public string RoutingKey { get; private init; } = null!;
    
    [Required]
    public int RetryCount { get; private set; } = 0;
    
    /// <summary>
    /// Error message in case of failure.
    /// </summary>
    [MaxLength(2000)]
    public string? Error { get; private set; } 
    public DateTime OccurredAt { get; private init; }
    public DateTime? UpdatedAt { get; private set; }
    
    #region Factory Methods
    
    /// <summary>
    /// Creates a new OutboxMessage in InProcess state.
    /// </summary>
    public static OutboxMessage Create(
        IEvent content, 
        string type,
        string routingKey)
    {
        return new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Content = JsonSerializer.Serialize(content, content.GetType()),
            Type = type,
            RoutingKey = routingKey,
            State = OutboxMessageState.InProcess,
            OccurredAt = DateTime.UtcNow
        };
    }
    
    #endregion
    
    #region Domain Methods
    
    public void MarkAsProcessed()
    {
        State = OutboxMessageState.Processed;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public void MarkAsFailed(string errorMessage)
    {
        State = OutboxMessageState.Failed;
        Error = errorMessage;
        RetryCount++;
        UpdatedAt = DateTime.UtcNow;
    }
    
    #endregion
}