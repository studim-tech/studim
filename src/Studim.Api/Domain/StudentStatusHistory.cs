using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Domain;

[Index(nameof(StudentId))]
[Index(nameof(CreatedAt))]
public class StudentStatusHistory
{
    public long Id { get; init; }
    
    [Required]
    public long StudentId { get; init; }
    
    [Required]
    public StudentStatus FromStatus { get; init; }
    
    [Required]
    public StudentStatus ToStatus { get; init; }
    
    [MaxLength(500)]
    public string? Comment { get; init; }
    
    public DateTime CreatedAt { get; init; }
    
    #region Related Entities
    public virtual Student? Student { get; init; }
    #endregion
    
    #region Factory Methods
    
    public static StudentStatusHistory Create(
        long studentId,
        StudentStatus fromStatus,
        StudentStatus toStatus,
        string? comment = null)
    {
        return new StudentStatusHistory
        {
            StudentId = studentId,
            FromStatus = fromStatus,
            ToStatus = toStatus,
            Comment = comment?.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }
    
    #endregion
}
