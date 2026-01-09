using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Domain;

public enum InvitationState
{
    /// <summary>
    /// Invitation sent, awaiting student registration
    /// </summary>
    Pending = 1,    
    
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
public class Invitation
{
    private const int DefaultExpirationDays = 7;
    private static readonly Dictionary<InvitationState, InvitationState[]> AllowedTransitions = new()
    {
        [InvitationState.Pending] = [InvitationState.Completed, InvitationState.Cancelled],
        [InvitationState.Completed] = [],
        [InvitationState.Cancelled] = []
    };
    
    public Guid Id { get; init; }
    
    [Required]
    [MaxLength(255)]
    public string Email { get; private init; } = null!;
    
    [Required]
    public DateTime ExpiresAt { get; private init; }

    [Required]
    public InvitationState State { get; private set; }
    
    [Required]
    public UserRole Role { get; private init; }
    
    public DateTime CreatedAt { get; private init; }
    public DateTime? UpdatedAt { get; private set; }
    
    #region Factory Methods
    
    /// <summary>
    /// Creates a new invitation for a student email
    /// </summary>
    public static Invitation Create(
        string email, 
        UserRole role,
        int expirationDays = DefaultExpirationDays)
    {
        var now = DateTime.UtcNow;
        var expiry = now.AddDays(expirationDays);
        return new Invitation
        {
            Email = email.ToLowerInvariant().Trim(),
            ExpiresAt = expiry,
            State = InvitationState.Pending,
            Role = role,
            CreatedAt = now
        };
    }
    
    #endregion

    #region Domain Methods
    
    /// <summary>
    /// Validates if a state transition is allowed
    /// </summary>
    private bool CanTransitionTo(InvitationState targetStatus)
        => AllowedTransitions.TryGetValue(State, out var allowed) 
           && allowed.Contains(targetStatus);
    
    /// <summary>
    /// Changes invitation state with domain validation.
    /// </summary>
    /// <param name="newState"></param>
    /// <returns></returns>
    public bool ChangeState(InvitationState newState)
    {
        if (!CanTransitionTo(newState))
            return false;
        
        State = newState;
        UpdatedAt = DateTime.UtcNow;
        return true;
    }
    #endregion
}
