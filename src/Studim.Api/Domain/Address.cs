using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Domain;

public enum AddressType
{
    /// <summary>
    /// Address used for registration purposes
    /// </summary>
    Registration = 1,
    
    /// <summary>
    /// Primary residence address
    /// </summary>
    Residence,
    
    /// <summary>
    /// Address used for mailing purposes
    /// </summary>
    Mailing,
    
    /// <summary>
    /// Address of the associated university
    /// </summary>
    University,
    
    /// <summary>
    /// Dormitory address
    /// </summary>
    Dormitory
}

[Index(nameof(StudentId))]
[Index(nameof(UniversityId))]
public class Address
{
    public long Id { get; init; }
    public long? StudentId { get; private init; }
    public long? UniversityId { get; private init; }
    
    [Required] 
    [MaxLength(200)] 
    public string Street { get; private set; } = null!;

    [Required] 
    [MaxLength(100)] 
    public string City { get; private set; } = null!;

    [Required] 
    [MaxLength(100)] 
    public string State { get; private set; } = null!;

    [Required] 
    [MaxLength(20)] 
    public string ZipCode { get; private set; } = null!;

    [Required] 
    [MaxLength(100)] 
    public string Country { get; private set; } = null!;

    public DateTime CreatedAt { get; private init; }
    public DateTime? UpdatedAt { get; private set; }

    #region MyRegion
    
    /// <summary>
    /// Student associated with this address.
    /// </summary>
    public virtual Student? Student { get; init; }

    /// <summary>
    /// University associated with this address.
    /// </summary>
    public virtual University? University { get; init; }
    
    #endregion
}