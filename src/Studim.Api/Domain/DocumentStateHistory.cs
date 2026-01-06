using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Domain;

[Index(nameof(DocumentId))]
[Index(nameof(CreatedAt))]
public class DocumentStateHistory
{
    public long Id { get; init; }
    
    [Required]
    public long DocumentId { get; private init; }
    
    [Required]
    public DocumentState FromState { get; private set; }
    
    [Required]
    public DocumentState ToState { get; private set; }
    public DateTime CreatedAt { get; private init; }
    
    #region Related Entities
    
    /// <summary>
    /// The document whose state has changed.
    /// </summary>
    public virtual Document? Document { get; init; }
    
    #endregion
    
    #region Factory Methods
    public static DocumentStateHistory Create(
        long documentId,
        DocumentState fromState,
        DocumentState toState)
    {
        return new DocumentStateHistory
        {
            DocumentId = documentId,
            FromState = fromState,
            ToState = toState,
            CreatedAt = DateTime.UtcNow
        };
    }
    #endregion
}