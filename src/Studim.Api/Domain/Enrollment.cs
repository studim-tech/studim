using System.ComponentModel.DataAnnotations;

namespace Studim.Api.Domain;

public enum EnrollmentStatus
{
    /// <summary>
    /// Student is currently enrolled at the university.
    /// </summary>
    Enrolled = 1,
    
    /// <summary>
    /// Student has graduated from the university.
    /// </summary>
    Graduated,
    
    /// <summary>
    /// Student has withdrawn from the university.
    /// </summary>
    Withdrawn
}

public class Enrollment
{
    private static readonly Dictionary<EnrollmentStatus, EnrollmentStatus[]> AllowedTransitions = new()
    {
        [EnrollmentStatus.Enrolled] = [EnrollmentStatus.Graduated, EnrollmentStatus.Withdrawn],
        [EnrollmentStatus.Graduated] = [EnrollmentStatus.Enrolled], // temporary re-enrollment allowed
        [EnrollmentStatus.Withdrawn] = [EnrollmentStatus.Enrolled] // temporary re-enrollment allowed
    };
    public long Id { get; init; }

    [Required]
    public long StudentId { get; private init; }

    [Required]
    public long SpecializationId { get; private set; }
    
    [Required]
    public EnrollmentStatus Status { get; private set; }

    public DateTime CreatedAt { get; private init; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? StatusChangedAt { get; private set; }
    
    #region Related Entities
    
    /// <summary>
    /// The student associated with this record.
    /// </summary>
    public virtual Student? Student { get; init; }
    
    /// <summary>
    /// The university associated with this record.
    /// </summary>
    public virtual Specialization? Specialization { get; init; }
    
    /// <summary>
    /// The history of status changes for this enrollment.
    /// </summary>
    public virtual ICollection<EnrollmentStatusHistory> StatusHistory { get; init; } = [];
    
    #endregion

    #region Domain Methods
    
    public void Update(
        long? specializationId)
    {
        SpecializationId = specializationId ?? SpecializationId;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Changes the enrollment status if the transition is valid
    /// </summary>
    /// <param name="toStatus"></param>
    /// <returns></returns>
    public bool ChangeStatus(EnrollmentStatus toStatus)
    {
        if (!CanTransitionTo(toStatus))
            return false;
        
        var now = DateTime.UtcNow;
        Status = toStatus;
        StatusChangedAt = now;
        UpdatedAt = now;
        
        StatusHistory.Add(
            EnrollmentStatusHistory.Create(
                enrollmentId: Id,
                fromStatus: Status,
                toStatus: toStatus));

        return true;
    }
    
    /// <summary>
    /// Validates if a status transition is allowed
    /// </summary>
    /// <param name="targetStatus"></param>
    /// <returns></returns>
    private bool CanTransitionTo(EnrollmentStatus targetStatus)
        => AllowedTransitions.TryGetValue(Status, out var allowed) 
           && allowed.Contains(targetStatus);

    /// <summary>
    /// Gets the list of allowed next statuses based on the current status
    /// </summary>
    /// <returns></returns>
    public IReadOnlyList<EnrollmentStatus> GetAllowedNextStatuses()
        => AllowedTransitions.TryGetValue(Status, out var allowed) 
            ? allowed : [];
    
    #endregion

    #region Factory Methods

    public static Enrollment Create(
        long studentId,
        long specializationId,
        EnrollmentStatus status = EnrollmentStatus.Enrolled) => new()
    {
        StudentId = studentId,
        SpecializationId = specializationId,
        Status = status,
        CreatedAt = DateTime.UtcNow
    };

    #endregion
}