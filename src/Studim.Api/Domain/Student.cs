using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Domain;

[Index(nameof(Email), IsUnique = true)]
public class Student
{
    public long Id { get; init; }

    [Required]
    [MaxLength(255)]
    public string Email { get; private set; } = null!;
    
    [Required]
    [MaxLength(100)]
    public string FirstName { get; private set; } = null!;
    
    [Required]
    [MaxLength(100)]
    public string LastName { get; private set; } = null!;
    
    [Required]
    public long InvitationId { get; private init; }
    
    public DateTime CreatedAt { get; init; }
    
    public DateTime? UpdatedAt { get; set; }
    
    public DateTime? DeletedAt { get; set; }
    
    #region Related Objects
    /// <summary>
    /// The invitation used to create this student
    /// </summary>
    public virtual Invitation? Invitation { get; init; }
    #endregion

    #region Factory Methods
    
    /// <summary>
    /// Creates a new student from a completed invitation
    /// </summary>
    public static Student CreateFromInvitation(
        string email,
        string firstName,
        string lastName,
        long invitationId)
    {
        return new Student
        {
            Email = email.ToLowerInvariant().Trim(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            InvitationId = invitationId,
            CreatedAt = DateTime.UtcNow
        };
    }
    
    #endregion

    #region Domain Methods
    
    /// <summary>
    /// Updates student profile information
    /// </summary>
    public void UpdateProfile(string firstName, string lastName)
    {
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// Soft delete the student
    /// </summary>
    public void Delete() 
        => DeletedAt = DateTime.UtcNow;
    
    /// <summary>
    /// Restore a soft-deleted student
    /// </summary>
    public void Restore() 
        => DeletedAt = null;
    
    #endregion
}