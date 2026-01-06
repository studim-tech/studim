using System.ComponentModel.DataAnnotations;

namespace Studim.Api.Domain;

public class University
{
    public long Id { get; init; }

    [Required]
    [MaxLength(200)]
    public string Name { get; private set; } = null!;
    
    public DateTime CreatedAt { get; private init; }
    public DateTime? UpdatedAt { get; private set; }
    
    #region Related Entities
    
    /// <summary>
    /// Address associated with the university.
    /// </summary>
    public virtual Address? Address { get; init; }

    /// <summary>
    /// Specializations offered by the university.
    /// </summary>
    public virtual ICollection<Specialization> Specializations { get; init; } = [];

    #endregion
}