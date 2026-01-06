using System.ComponentModel.DataAnnotations;

namespace Studim.Api.Domain;

public class Curator
{
    public long Id { get; init; }
    
    [Required]
    public long UserId { get; private init; }

    [Required]
    [MaxLength(100)]
    public string FirstName { get; private set; } = null!;

    [Required]
    [MaxLength(100)]
    public string LastName { get; private set; } = null!;

    public DateTime CreatedAt { get; private init; }
    public DateTime? UpdatedAt { get; private set; }
    
    #region Related Entities
    
    /// <summary>
    /// The associated user account for the curator.
    /// </summary>
    public virtual User? User { get; init; }
    
    #endregion

    #region Factory Methods

    public static Curator Create(
        string firstName, 
        string lastName,
        long userId)
    {
        var now = DateTime.UtcNow;
        return new Curator
        {
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            UserId = userId,
            CreatedAt = now
        };
    }

    #endregion

    #region Domain Methods

    public void Update(string? firstName, string? lastName)
    {
        FirstName = firstName?.Trim() ?? FirstName;
        LastName = lastName?.Trim() ?? LastName;
        UpdatedAt = DateTime.UtcNow;
    }

    #endregion
}