using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Studim.Api.Domain;

[Index(nameof(Code), IsUnique = true)]
public class DocumentType
{
    public long Id { get; init; }
    
    [Required]
    [MaxLength(200)]
    public string Name { get; private set; } = null!;
    
    [Required]
    [MaxLength(100)]
    public string Code { get; private set; } = null!;
    
    [MaxLength(500)]
    public string? Description { get; private set; }
    
    [Required]
    [MaxLength(100)]
    public string Stage { get; private set; } = null!;
    
    public DateOnly? DeadlineAt { get; private set; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; private set; }
    
    #region Factory Methods
    
    public static DocumentType Create(
        string name, 
        string code, 
        string stage,
        string? description = null,
        DateOnly? deadlineAt = null)
    {
        return new DocumentType
        {
            Stage = stage.Trim(),
            Name = name.Trim(),
            Code = code.Trim().ToUpperInvariant(),
            Description = description?.Trim(),
            DeadlineAt = deadlineAt,
            CreatedAt = DateTime.UtcNow
        };
    }
    
    #endregion
    
    #region Domain Methods
    
    public void Update(
        string? name,
        string? code,
        string? stage,
        string? description,
        DateOnly? deadlineAt = null)
    {
        Name = name?.Trim() ?? Name;
        DeadlineAt = deadlineAt ?? DeadlineAt;
        Stage = stage?.Trim() ?? Stage;
        Code = code?.Trim().ToUpperInvariant() ?? Code;
        Description = description?.Trim() ?? Description;
        UpdatedAt = DateTime.UtcNow;
    }
    
    #endregion
}