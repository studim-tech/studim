using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Domain;



[Index(nameof(StudentId))]
public class Contact
{
    public long Id { get; init; }
    
    public long StudentId { get; private init; } 
    
    [Required]
    [MaxLength(100)]
    public string Name { get; private set; } = null!;
    
    [Phone]
    [MaxLength(15)]
    public string? PhoneNumber { get; private set; }
    
    [EmailAddress]
    [MaxLength(254)]
    public string? Email { get; private set; }
    
    [MaxLength(500)]
    public string? Description { get; private set; }
    
    public DateTime CreatedAt { get; private init; }
    
    public DateTime? UpdatedAt { get; private set; }
    
    #region Related Entities
    
    /// <summary>
    /// The associated student for the contact.
    /// </summary>
    public virtual Student? Student { get; init; }
    
    #endregion
    
    #region Factory Methods
    
    public static Contact Create(
        string name,
        long studentId,
        string? phoneNumber,
        string? email,
        string? description)
    {
        return new Contact
        {
            Name = name.Trim(),
            StudentId = studentId,
            PhoneNumber = phoneNumber?.Trim(),
            Email = email?.Trim(),
            Description = description?.Trim(),
            CreatedAt = DateTime.UtcNow
        };
    }
    
    #endregion
    
    #region Domain Methods
    
    public void Update(
        string? name,
        string? phoneNumber,
        string? email,
        string? description)
    {
        Name = name?.Trim() ?? Name;
        PhoneNumber = phoneNumber?.Trim() ?? PhoneNumber;
        Email = email?.Trim() ?? Email;
        Description = description?.Trim() ?? Description;
        UpdatedAt = DateTime.UtcNow;
    }
    
    #endregion
}