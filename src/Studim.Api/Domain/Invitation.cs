using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Domain;

public enum InvitationStatus
{
    /// <summary>
    /// Invitation sent, awaiting student registration
    /// </summary>
    Pending,    
    
    /// <summary>
    /// Student has completed registration
    /// </summary>
    Completed,  
    
    /// <summary>
    /// Invitation was cancelled by admin
    /// </summary>
    Cancelled   
}

[Index(nameof(Email), IsUnique = true)]
[Index(nameof(Token), IsUnique = true)]
public class Invitation
{
    private const int DefaultExpirationDays = 7;
    public long Id { get; init; }
    
    [Required]
    [MaxLength(255)]
    public string Email { get; private init; } = null!;
    
    [Required]
    [MaxLength(64)]
    public string Token { get; private init; } = null!;
    
    [Required]
    public DateTime ExpiresAt { get; private init; }

    [Required]
    public InvitationStatus Status { get; private set; }
    
    public DateTime CreatedAt { get; init; }
    
    public DateTime? UpdatedAt { get; set; }
    
    #region Factory Methods
    
    /// <summary>
    /// Creates a new invitation for a student email
    /// </summary>
    public static Invitation Create(
        string email, 
        string token,
        int expirationDays = DefaultExpirationDays)
    {
        return new Invitation
        {
            Email = email.ToLowerInvariant().Trim(),
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddDays(expirationDays),
            Status = InvitationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }
    
    #endregion

    #region Domain Methods
    
    /// <summary>
    /// Indicates whether the invitation has been completed
    /// </summary>
    public bool IsCompleted => 
        Status == InvitationStatus.Completed;
    
    /// <summary>
    /// Mark the invitation as completed when the student registers
    /// </summary>
    public void Complete()
    {
        Status = InvitationStatus.Completed;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// Mark the invitation as cancelled by admin
    /// </summary>
    public void Cancel()
    {
        Status = InvitationStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }
    #endregion
}
