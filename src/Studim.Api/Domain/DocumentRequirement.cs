using System.ComponentModel.DataAnnotations;

namespace Studim.Api.Domain;

public class DocumentRequirement
{
    public long Id { get; init; }
    
    [Required]
    public long DocumentTypeId { get; private set; }
    
    [Required]
    public StudentStatus RequiredForStatus { get; private set; }
    
    [Required]
    public bool IsMandatory { get; private set; }
    
    [Required]
    public bool IsRequiredPhysicalCopy { get; private set; }
    
    public DateOnly? DeadlineAt { get; private set; }
    
    public DateTime CreatedAt { get; init; }
    
    public DateTime? UpdatedAt { get; private set; }
    
    #region Related Entities
    
    /// <summary>
    /// The type of document required.
    /// </summary>
    public virtual DocumentType? DocumentType { get; init; }
    
    #endregion
    
    #region Factory Methods
    
    public static DocumentRequirement Create(
        StudentStatus requiredForStatus,
        long documentTypeId,
        bool isMandatory,
        bool isRequiredPhysicalCopy,
        DateOnly? deadline)
    {
        return new DocumentRequirement
        {
            DocumentTypeId = documentTypeId,
            RequiredForStatus = requiredForStatus,
            IsMandatory = isMandatory,
            IsRequiredPhysicalCopy = isRequiredPhysicalCopy,
            DeadlineAt = deadline,
            CreatedAt = DateTime.UtcNow
        };
    }
    
    #endregion

    #region Domain Methods
    
    public void Update(
        StudentStatus requiredForStatus,
        long documentTypeId,
        bool isMandatory,
        bool isRequiredPhysicalCopy,
        DateOnly? deadline)
    {
        RequiredForStatus = requiredForStatus;
        DocumentTypeId = documentTypeId;
        IsMandatory = isMandatory;
        IsRequiredPhysicalCopy = isRequiredPhysicalCopy;
        DeadlineAt = deadline;
        UpdatedAt = DateTime.UtcNow;
    }

    #endregion
}