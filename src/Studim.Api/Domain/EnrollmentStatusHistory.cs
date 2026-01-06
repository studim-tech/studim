using System.ComponentModel.DataAnnotations;

namespace Studim.Api.Domain;

public class EnrollmentStatusHistory
{
    public long Id { get; init; }

    public long EnrollmentId { get; private init; }

    [Required]
    public EnrollmentStatus FromStatus { get; private init; }

    [Required]
    public EnrollmentStatus ToStatus { get; private init; }

    public DateTime CreatedAt { get; private init; }

    #region Related Entities

    /// <summary>
    /// The enrollment whose status has changed.
    /// </summary>
    public virtual Enrollment? Enrollment { get; init; }

    #endregion

    #region Factory Methods

    public static EnrollmentStatusHistory Create(
        long enrollmentId,
        EnrollmentStatus fromStatus,
        EnrollmentStatus toStatus)
    {
        var now = DateTime.UtcNow;
        return new EnrollmentStatusHistory
        {
            EnrollmentId = enrollmentId,
            FromStatus = fromStatus,
            ToStatus = toStatus,
            CreatedAt = now
        };
    }

    #endregion
}