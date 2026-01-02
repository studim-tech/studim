using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Domain;

[Index(nameof(DocumentId))]
[Index(nameof(CreatedAt))]
public class DocumentStateHistory
{
    public long Id { get; set; }
    
    [Required]
    public long DocumentId { get; set; }
    
    [Required]
    public DocumentState FromState { get; set; }
    
    [Required]
    public DocumentState ToState { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    #region Related Entities
    /// <summary>
    /// The document whose state has changed.
    /// </summary>
    public virtual StudentDocument? Document { get; set; }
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