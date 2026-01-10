using System.ComponentModel.DataAnnotations;

namespace Studim.Api.Domain;

public enum DocumentState
{
    /// <summary>
    /// Document has been uploaded by student.
    /// </summary>
    Uploaded = 1,
    
    /// <summary>
    /// Physical copy has been sent.
    /// </summary>
    Sent,
    
    /// <summary>
    /// Physical copy received by admin.
    /// </summary>
    Received,
    
    /// <summary>
    /// Document has been approved by admin.
    /// </summary>
    Approved,
    
    /// <summary>
    /// Document has been rejected by admin.
    /// </summary>
    Rejected
}

public class Document
{
    private static readonly Dictionary<DocumentState, DocumentState[]> AllowedTransitions = new()
    {
        [DocumentState.Uploaded] = [DocumentState.Sent, DocumentState.Approved, DocumentState.Rejected],
        [DocumentState.Sent] = [DocumentState.Received],
        [DocumentState.Received] = [DocumentState.Approved, DocumentState.Rejected],
        [DocumentState.Approved] = [DocumentState.Uploaded], // temporary re-upload allowed
        [DocumentState.Rejected] = [DocumentState.Uploaded]
    };

    public long Id { get; init; }
    
    [Required]
    public long StudentId { get; private init; }
    
    [Required]
    public long TypeId { get; private init; }
    
    [Required]
    [MaxLength(255)]
    public string FileName { get; private set; } = null!;
    
    [Required]
    [MaxLength(100)]
    public string ContentType { get; private set; } = null!;
    public long SizeInBytes { get; private set; }
    
    [Required]
    [MaxLength(500)]
    public string BlobUri { get; private set; } = null!;
    
    [Required]
    public DocumentState State { get; private set; }
    public DateTime CreatedAt { get; private init; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? StateChangedAt { get; private set; }
    
    #region Related Entities
    
    /// <summary>
    /// The student who owns this document.
    /// </summary>
    public virtual Student? Student { get; init; }
    
    /// <summary>
    /// The type of this document.
    /// </summary>
    public virtual DocumentType? Type { get; init; }
    
    /// <summary>
    /// History of all state transitions for this document.
    /// </summary>
    public virtual ICollection<DocumentStateHistory> StateHistory { get; init; } = [];
    
    #endregion
    
    #region Factory Methods
    
    public static Document Create(
        long studentId,
        long typeId,
        string fileName,
        string contentType,
        long sizeInBytes,
        string blobUri)
    {
        return new Document
        {
            StudentId = studentId,
            TypeId = typeId,
            FileName = fileName.Trim(),
            ContentType = contentType,
            SizeInBytes = sizeInBytes,
            BlobUri = blobUri,
            State = DocumentState.Uploaded,
            CreatedAt = DateTime.UtcNow,
            StateChangedAt = DateTime.UtcNow
        };
    }
    
    #endregion
    
    #region Domain Methods
    
    /// <summary>
    /// Updates the file for this document (re-upload).
    /// </summary>
    public void UpdateFile(string fileName, string contentType, long sizeInBytes, string blobUri)
    {
        FileName = fileName.Trim();
        ContentType = contentType;
        SizeInBytes = sizeInBytes;
        BlobUri = blobUri;
        UpdatedAt = DateTime.UtcNow;
        
        if (State == DocumentState.Rejected)
        {
            ChangeState(DocumentState.Uploaded);
        }
    }
    
    /// <summary>
    /// Attempts to change the state of the document.
    /// Returns true if the transition was successful, false otherwise.
    /// </summary>
    public bool ChangeState(DocumentState newState)
    {
        if (!CanTransitionTo(newState))
            return false;

        var previousState = State;
        var now = DateTime.UtcNow;

        State = newState;
        UpdatedAt = now;
        StateChangedAt = now;
        
        StateHistory.Add(DocumentStateHistory.Create(
            documentId: Id,
            fromState: previousState,
            toState: newState));
        
        return true;
    }
    
    /// <summary>
    /// Gets the list of allowed next states from the current state.
    /// </summary>
    public IReadOnlyList<DocumentState> GetAllowedNextStates()
        => AllowedTransitions.TryGetValue(State, out var allowed) ? allowed : [];
    
    /// <summary>
    /// Checks if transition to target state is allowed from current state.
    /// </summary>
    private bool CanTransitionTo(DocumentState targetState)
        => AllowedTransitions.TryGetValue(State, out var allowed) && allowed.Contains(targetState);
    
    #endregion
}