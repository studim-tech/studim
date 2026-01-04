using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Domain;

public enum StudentStatus
{
    /// <summary>
    /// Initial status - student has submitted application
    /// </summary>
    Application = 0,
    
    /// <summary>
    /// Student is in the process of relocating
    /// </summary>
    Relocation = 1,
    
    /// <summary>
    /// Student is going through legalization process
    /// </summary>
    Legalization = 2,
    
    /// <summary>
    /// Process completed and confirmed
    /// </summary>
    Completed = 3
}

[Index(nameof(InvitationId))]
public class Student
{
    private static readonly Dictionary<StudentStatus, StudentStatus[]> AllowedTransitions = new()
    {
        [StudentStatus.Application] = [StudentStatus.Relocation, StudentStatus.Completed],
        [StudentStatus.Relocation] = [StudentStatus.Legalization, StudentStatus.Completed],
        [StudentStatus.Legalization] = [StudentStatus.Completed],
        [StudentStatus.Completed] = [] 
    };

    public long Id { get; init; }
    
    [Required]
    public long UserId { get; private init; }

    [Required]
    [MaxLength(100)]
    public string FirstName { get; private set; } = null!;
    
    [Required]
    [MaxLength(100)]
    public string LastName { get; private set; } = null!;
    
    [Required]
    public StudentStatus Status { get; private set; } = StudentStatus.Application;
    
    [Required]
    public long InvitationId { get; private init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? StatusChangedAt { get; private set; }
    
    #region Related Entities
    
    /// <summary>
    /// Associated invitation
    /// </summary>
    public virtual Invitation? Invitation { get; init; }
    
    /// <summary>
    /// Associated user account
    /// </summary>
    public virtual User? User { get; init; }
    
    /// <summary>
    /// History of all status transitions
    /// </summary>
    public virtual ICollection<StudentStatusHistory> StatusHistory { get; init; } = [];
    
    /// <summary>
    /// Documents uploaded by this student
    /// </summary>
    public virtual ICollection<StudentDocument> Documents { get; init; } = [];
    
    #endregion
    
    #region Factory Methods
    
    public static Student CreateFromInvitation(
        string firstName,
        string lastName,
        long userId,
        long invitationId)
    {
        var now = DateTime.UtcNow;
        return new Student
        {
            UserId = userId,
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            InvitationId = invitationId,
            Status = StudentStatus.Application,
            CreatedAt = now,
            StatusChangedAt = now
        };
    }
    
    #endregion

    #region Domain Methods
    
    public void Update(string firstName, string lastName)
    {
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Changes student status with domain validation.
    /// Returns true if status changed successfully, false otherwise.
    /// </summary>
    public bool ChangeStatus(StudentStatus newStatus)
    {
        if (!CanTransitionTo(newStatus))
            return false;

        var previousStatus = Status;
        var now = DateTime.UtcNow;

        Status = newStatus;
        StatusChangedAt = now;
        UpdatedAt = now;

        StatusHistory.Add(StudentStatusHistory.Create(
            studentId: Id,
            fromStatus: previousStatus,
            toStatus: newStatus));

        return true;
    }

    /// <summary>
    /// Checks if transition to target status is allowed from current status.
    /// </summary>
    private bool CanTransitionTo(StudentStatus targetStatus)
        => AllowedTransitions.TryGetValue(Status, out var allowed) 
            && allowed.Contains(targetStatus);
    
    /// <summary>
    /// Gets the list of allowed next statuses from the current status.
    /// </summary>
    public IReadOnlyList<StudentStatus> GetAllowedNextStatuses()
        => AllowedTransitions.TryGetValue(Status, out var allowed) ? allowed : [];
    
    /// <summary>
    /// Adds a new document for the student based on the given requirement.
    /// </summary>
    /// <param name="requirementId"></param>
    /// <returns></returns>
    public StudentDocument AddDocument(long requirementId)
    {
        var document = StudentDocument.Create(
            studentId: Id,
            requirementId: requirementId);

        Documents.Add(document);
        
        return document;
    }
    #endregion
}