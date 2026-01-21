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

/// <summary>
/// Represents a document submission for a specific document type by a student.
/// Contains the state and a collection of files.
/// </summary>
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
    /// All files uploaded for this document.
    /// </summary>
    public virtual ICollection<DocumentFile> Files { get; init; } = [];
    
    /// <summary>
    /// History of all state transitions for this document.
    /// </summary>
    public virtual ICollection<DocumentStateHistory> StateHistory { get; init; } = [];
    
    #endregion
    
    #region Factory Methods
    
    /// <summary>
    /// Creates a new document with default Uploaded state (used by students).
    /// </summary>
    public static Document Create(long studentId, long typeId)
    {
        return Create(studentId, typeId, DocumentState.Uploaded);
    }
    
    /// <summary>
    /// Creates a new document with specified state (used by curators).
    /// </summary>
    public static Document Create(
        long studentId, 
        long typeId,
        DocumentState state)
    {
        return new Document
        {
            StudentId = studentId,
            TypeId = typeId,
            State = state,
            CreatedAt = DateTime.UtcNow,
            StateChangedAt = DateTime.UtcNow
        };
    }
    
    #endregion
    
    #region Domain Methods
    
    /// <summary>
    /// Clears all existing files and returns their blob URIs for deletion from storage.
    /// </summary>
    public IReadOnlyList<string> ClearFiles()
    {
        var blobUris = Files.Select(f => f.BlobUri).ToList();
        Files.Clear();
        return blobUris;
    }
    
    /// <summary>
    /// Adds a new file to this document.
    /// If the document was rejected, automatically changes state to Uploaded.
    /// </summary>
    public DocumentFile AddFile(
        string fileName, 
        string contentType, 
        long sizeInBytes, 
        string blobUri)
    {
        var file = DocumentFile.Create(Id, fileName, contentType, sizeInBytes, blobUri);
        Files.Add(file);
        UpdatedAt = DateTime.UtcNow;
        
        if (State == DocumentState.Rejected)
        {
            ChangeState(DocumentState.Uploaded);
        }
        
        return file;
    }
    
    /// <summary>
    /// Removes a specific file from this document.
    /// Returns the blob URI of the removed file for storage deletion, or null if not found.
    /// </summary>
    public string? RemoveFile(long fileId)
    {
        var file = Files.FirstOrDefault(f => f.Id == fileId);
        if (file is null)
            return null;
        
        var blobUri = file.BlobUri;
        Files.Remove(file);
        UpdatedAt = DateTime.UtcNow;
        
        return blobUri;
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
        => AllowedTransitions.TryGetValue(State, out var allowed) 
           && allowed.Contains(targetState);
    
    #endregion
}