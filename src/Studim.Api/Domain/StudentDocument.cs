using System.ComponentModel.DataAnnotations;

namespace Studim.Api.Domain;

public enum DocumentState
{
    /// <summary>
    /// Awaiting student to upload files.
    /// </summary>
    Pending = 0,
    
    /// <summary>
    /// Student has uploaded the document.
    /// </summary>
    Uploaded = 1,
    
    /// <summary>
    /// Physical copy has been sent (only for IsRequiredPhysicalCopy).
    /// </summary>
    Sent = 2,
    
    /// <summary>
    /// Physical copy received by admin (only for IsRequiredPhysicalCopy).
    /// </summary>
    Received = 3,
    
    /// <summary>
    /// Document has been approved by admin.
    /// </summary>
    Approved = 4,
    
    /// <summary>
    /// Document has been rejected by admin.
    /// </summary>
    Rejected = 5
}

public class StudentDocument
{
    private static readonly Dictionary<DocumentState, DocumentState[]> AllowedTransitions = new()
    {
        [DocumentState.Pending] = [DocumentState.Uploaded],
        [DocumentState.Uploaded] = [DocumentState.Sent, DocumentState.Approved, DocumentState.Rejected],
        [DocumentState.Sent] = [DocumentState.Received],
        [DocumentState.Received] = [DocumentState.Approved, DocumentState.Rejected],
        [DocumentState.Approved] = [],
        [DocumentState.Rejected] = [DocumentState.Uploaded]
    };

    public long Id { get; init; }
    
    [Required]
    public long StudentId { get; init; }
    
    [Required]
    public long DocumentRequirementId { get; init; }
    
    [Required]
    public DocumentState State { get; private set; } = DocumentState.Pending;
    
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? StateChangedAt { get; private set; }
    
    #region Related Entities
    
    /// <summary>
    /// The student who owns this document.
    /// </summary>
    public virtual Student? Student { get; init; }
    
    /// <summary>
    /// The document requirement this student document fulfills.
    /// </summary>
    public virtual DocumentRequirement? DocumentRequirement { get; init; }
    
    /// <summary>
    /// The blobs (files) associated with this student document.
    /// </summary>
    public virtual ICollection<DocumentBlob> Blobs { get; init; } = [];
    
    /// <summary>
    /// History of all state transitions for this document.
    /// </summary>
    public virtual ICollection<DocumentStateHistory> StateHistory { get; init; } = [];
    
    #endregion
    
    #region Factory Methods
    
    public static StudentDocument Create(long studentId, long requirementId)
    {
        return new StudentDocument
        {
            StudentId = studentId,
            DocumentRequirementId = requirementId,
            State = DocumentState.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }
    
    #endregion
    
    #region Domain Methods
    
    /// <summary>
    /// Adds a file blob to the document and transitions state to Uploaded.
    /// </summary>
    public void AddBlob(string fileName, string contentType, long sizeInBytes, string blobUri)
    {
        var blob = DocumentBlob.Create(
            studentDocumentId: Id,
            fileName: fileName,
            contentType: contentType,
            sizeInBytes: sizeInBytes,
            blobUri: blobUri);
        
        Blobs.Add(blob);
        
        // Auto-transition to Uploaded when first blob is added
        if (State == DocumentState.Pending)
        {
            State = DocumentState.Uploaded;
            StateChangedAt = DateTime.UtcNow;
        }
        
        UpdatedAt = DateTime.UtcNow;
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