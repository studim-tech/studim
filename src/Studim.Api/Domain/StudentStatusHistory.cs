using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Domain;

[Index(nameof(StudentId))]
[Index(nameof(CreatedAt))]
public class StudentStatusHistory
{
    public long Id { get; init; }
    
    [Required]
    public long StudentId { get; private init; }
    
    [Required]
    public StudentStatus FromStatus { get; private init; }
    
    [Required]
    public StudentStatus ToStatus { get; private init; }
    
    public DateTime CreatedAt { get; private init; }
    
    #region Related Entities
    
    /// <summary>
    /// The student whose status has changed.
    /// </summary>
    public virtual Student? Student { get; init; }
    
    #endregion
    
    #region Factory Methods
    
    public static StudentStatusHistory Create(
        long studentId,
        StudentStatus fromStatus,
        StudentStatus toStatus)
    {
        return new StudentStatusHistory
        {
            StudentId = studentId,
            FromStatus = fromStatus,
            ToStatus = toStatus,
            CreatedAt = DateTime.UtcNow
        };
    }
    
    #endregion
}
