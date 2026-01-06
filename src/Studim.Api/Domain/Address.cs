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
    public AddressType Type { get; private set; }
    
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

    #region Factory Methods

    public static Address CreateForStudent(
        AddressType type,
        long studentId,
        string street,
        string city,
        string state,
        string zipCode,
        string country) => new() 
        {
            Type = type,
            StudentId = studentId,
            Street = street,
            City = city,
            State = state,
            ZipCode = zipCode,
            Country = country,
            CreatedAt = DateTime.UtcNow
        };

    public static Address CreateForUniversity(
        long universityId,
        string street,
        string city,
        string state,
        string zipCode,
        string country) => new()
        {
            Type = AddressType.University,
            UniversityId = universityId,
            Street = street,
            City = city,
            State = state,
            ZipCode = zipCode,
            Country = country,
            CreatedAt = DateTime.UtcNow
        };

    #endregion

    #region Domain Methods

    public void Update(
        AddressType? type,
        string? street,
        string? city,
        string? state,
        string? zipCode,
        string? country)
    {
        Type = type ?? Type;
        Street = street?.Trim() ?? Street;
        City = city?.Trim() ?? City;
        State = state?.Trim() ?? State;
        ZipCode = zipCode?.Trim() ?? ZipCode;
        Country = country?.Trim() ?? Country;
        UpdatedAt = DateTime.UtcNow;
    }

    #endregion
}