using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Domain;

public enum StudentStatus
{
    /// <summary>
    /// Initial status - student has submitted application
    /// </summary>
    Application = 1,
    
    /// <summary>
    /// Student is in the process of relocating
    /// </summary>
    Relocation,
    
    /// <summary>
    /// Student is going through legalization process
    /// </summary>
    Legalization,
    
    /// <summary>
    /// Process completed and confirmed
    /// </summary>
    Completed
}

[Index(nameof(UserId), IsUnique = true)]
public class Student
{
    private static readonly Dictionary<StudentStatus, StudentStatus[]> AllowedTransitions = new()
    {
        [StudentStatus.Application] = [StudentStatus.Relocation, StudentStatus.Completed],
        [StudentStatus.Relocation] = [StudentStatus.Legalization, StudentStatus.Completed],
        [StudentStatus.Legalization] = [StudentStatus.Completed],
        [StudentStatus.Completed] = [StudentStatus.Application] // temporary reset allowed 
    };

    public long Id { get; init; }
    
    [Required]
    public long UserId { get; private init; }
    
    public long? CuratorId { get; private set; }

    [Required]
    [MaxLength(100)]
    public string FirstName { get; private set; } = null!;
    
    [Required]
    [MaxLength(100)]
    public string LastName { get; private set; } = null!;
    
    [Required]
    public StudentStatus Status { get; private set; } = StudentStatus.Application;

    [Phone]
    [Required]
    [MaxLength(20)]
    public string PhoneNumber { get; private set; } = null!;
    
    [Required]
    public DateOnly DateOfBirth { get; private set; }
    
    public DateTime CreatedAt { get; private init; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? StatusChangedAt { get; private set; }
    
    #region Related Entities
    
    /// <summary>
    /// Associated user account
    /// </summary>
    public virtual User? User { get; init; }
    
    /// <summary>
    /// Assigned curator
    /// </summary>
    public virtual Curator? Curator { get; init; }
    
    /// <summary>
    /// History of all status transitions
    /// </summary>
    public virtual ICollection<StudentStatusHistory> StatusHistory { get; init; } = [];
    
    /// <summary>
    /// Documents uploaded by this student
    /// </summary>
    public virtual ICollection<Document> Documents { get; init; } = [];
    
    /// <summary>
    /// Addresses associated with this student
    /// </summary>
    public virtual ICollection<Address> Addresses { get; init; } = [];
    
    #endregion
    
    #region Factory Methods
    
    public static Student CreateFromInvitation(
        string firstName,
        string lastName,
        string phoneNumber,
        DateOnly dateOfBirth,
        long userId)
    {
        var now = DateTime.UtcNow;
        return new Student
        {
            UserId = userId,
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            PhoneNumber = phoneNumber.Trim(),
            DateOfBirth = dateOfBirth,
            Status = StudentStatus.Application,
            CreatedAt = now,
            StatusChangedAt = now
        };
    }
    
    #endregion

    #region Domain Methods
    
    public string FullName => $"{FirstName} {LastName}";
    
    /// <summary>
    /// Updates student's personal information.
    /// </summary>
    /// <param name="firstName"></param>
    /// <param name="lastName"></param>
    /// <param name="phoneNumber"></param>
    /// <param name="dateOfBirth"></param>
    /// <param name="curatorId"></param>
    public void Update(
        string? firstName, 
        string? lastName,
        string? phoneNumber,
        DateOnly? dateOfBirth,
        long? curatorId = null)
    {
        FirstName = firstName?.Trim() ?? FirstName;
        LastName = lastName?.Trim() ?? LastName;
        PhoneNumber = phoneNumber?.Trim() ?? PhoneNumber;
        DateOfBirth = dateOfBirth ?? DateOfBirth;
        CuratorId = curatorId ?? CuratorId;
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
    
    #endregion
}