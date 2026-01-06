using System.ComponentModel.DataAnnotations;

namespace Studim.Api.Domain;

public class Specialization
{
    public long Id { get; init; }

    [Required]
    public long UniversityId { get; private init; }

    [Required]
    [MaxLength(200)]
    public string Name { get; private set; } = null!;
    
    // requirements like GPA, credits, etc can be here

    public DateTime CreatedAt { get; private init; }
    public DateTime? UpdatedAt { get; private set; }

    #region Related Entities

    /// <summary>
    /// The university associated with this specialization.
    /// </summary>
    public virtual University? University { get; init; }

    #endregion

    #region Factory Methods

    public static Specialization Create(
        long universityId,
        string name) => new()
    {
        UniversityId = universityId,
        Name = name,
        CreatedAt = DateTime.UtcNow
    };

    #endregion

    #region Domain Methods

    public void Update(string? name)
    {
        Name = name?.Trim() ?? Name;
        UpdatedAt = DateTime.UtcNow;
    }

    #endregion
}