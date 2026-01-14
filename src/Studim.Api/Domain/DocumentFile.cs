using System.ComponentModel.DataAnnotations;

namespace Studim.Api.Domain;

public class DocumentFile
{
    public long Id { get; init; }
    
    [Required]
    public long DocumentId { get; private init; }
    
    [Required]
    [MaxLength(255)]
    public string FileName { get; private set; } = null!;
    
    [Required]
    [MaxLength(100)]
    public string ContentType { get; private set; } = null!;
    
    public long SizeInBytes { get; private set; }
    
    [Required]
    [MaxLength(500)]
    public string BlobUri { get; private set; } = null!;
    
    public DateTime CreatedAt { get; private init; }
    
    #region Related Entities
    
    /// <summary>
    /// The document this file belongs to.
    /// </summary>
    public virtual Document? Document { get; init; }
    
    #endregion
    
    #region Factory Methods
    
    public static DocumentFile Create(
        long documentId,
        string fileName,
        string contentType,
        long sizeInBytes,
        string blobUri)
    {
        return new DocumentFile
        {
            DocumentId = documentId,
            FileName = fileName.Trim(),
            ContentType = contentType,
            SizeInBytes = sizeInBytes,
            BlobUri = blobUri,
            CreatedAt = DateTime.UtcNow
        };
    }
    
    #endregion
}
