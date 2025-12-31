using System.ComponentModel.DataAnnotations;

namespace Studim.Api.Domain;

public class Student 
{
    public long Id { get; init; }
    
    [Required]
    [MaxLength(100)]
    public string FirstName { get; init; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string LastName { get; init; } = string.Empty;
}