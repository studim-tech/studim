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
    public long Id { get; init; }

    [Required]
    public long StudentId { get; private init; }

    [Required]
    public long UniversityId { get; private init; }
    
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
    public virtual University? University { get; init; }
    
    /// <summary>
    /// The history of status changes for this enrollment.
    /// </summary>
    public virtual ICollection<EnrollmentStatusHistory> StatusHistories { get; init; } = [];
    
    #endregion
}