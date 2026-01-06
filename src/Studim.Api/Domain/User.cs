using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Domain;

public enum UserRole
{
    /// <summary>
    /// A regular student user.
    /// </summary>
    Student = 1,
    
    /// <summary>
    /// A curator user with elevated permissions.
    /// </summary>
    Curator,
}

public enum ExternalProvider
{
    /// <summary>
    /// Google OAuth provider.
    /// </summary>
    Google = 1,
    
    /// <summary>
    /// Facebook OAuth provider.
    /// </summary>
    Facebook
}

[Index(nameof(Provider), nameof(ExternalProviderId), IsUnique = true)]
[Index(nameof(Email), IsUnique = true)]
public class User
{
    public long Id { get; init; }
    
    [Required]
    [MaxLength(255)]
    public string Email { get; private set; } = null!;
    
    [Required]
    public UserRole Role { get; private set; }
    
    [Required]
    public ExternalProvider Provider { get; private init; } 
    
    [Required]
    [MaxLength(255)]
    public string ExternalProviderId { get; private init; } = null!;
    
    [Required]
    public long InvitationId { get; private init; }
    
    public DateTime CreatedAt { get; private init; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    
    #region Related Entities
    
    /// <summary>
    /// The student profile associated with this user, if the user has a student role.
    /// </summary>
    public Student? Student { get; init; }
    
    /// <summary>
    /// The curator associated with this user, if the user has a curator role.
    /// </summary>
    public Curator? Curator { get; init; }
    
    /// <summary>
    /// The invitation used during user registration.
    /// </summary>
    public Invitation? Invitation { get; init; }
    
    #endregion
    
    #region Factory Methods
    
    public static User Create(
        string email,
        UserRole role,
        ExternalProvider provider,
        string externalProviderId,
        long invitationId)
    {
        var now = DateTime.UtcNow;
        return new User
        {
            Email = email,
            Role = role,
            Provider = provider,
            ExternalProviderId = externalProviderId,
            InvitationId = invitationId,
            CreatedAt = now
        };
    }
    
    #endregion
    
    #region Domain Methods
    
    public void UpdateEmail(string? newEmail)
    {
        Email = newEmail ?? Email;
        UpdatedAt = DateTime.UtcNow;
    }
    
    /// <summary>
    /// Updates the last login timestamp to the current UTC time.
    /// </summary>
    public void UpdateLastLogin() 
        => LastLoginAt = DateTime.UtcNow;
    
    #endregion
}