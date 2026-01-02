using System.ComponentModel.DataAnnotations;

namespace Studim.Api.Domain;

public class DocumentBlob
{
    public long Id { get; init; }
    
    [Required]
    public long StudentDocumentId { get; init; }
    
    [Required, MaxLength(255)]
    public string FileName { get; private set; } = null!;
    
    [Required, MaxLength(100)]
    public string ContentType { get; private set; } = null!;
    
    public long SizeInBytes { get; private set; }
    
    [Required, MaxLength(500)]
    public string BlobUri { get; private set; } = null!;
    
    public DateTime UploadedAt { get; init; }
    
    #region Related Entities
    
    /// <summary>
    /// The student document associated with this blob.
    /// </summary>
    public virtual StudentDocument? StudentDocument { get; init; }
    
    #endregion
    
    #region Factory Methods
    
    public static DocumentBlob Create(
        long studentDocumentId,
        string fileName,
        string contentType,
        long sizeInBytes,
        string blobUri)
    {
        return new DocumentBlob
        {
            StudentDocumentId = studentDocumentId,
            FileName = fileName.Trim(),
            ContentType = contentType,
            SizeInBytes = sizeInBytes,
            BlobUri = blobUri,
            UploadedAt = DateTime.UtcNow
        };
    }
    
    #endregion
}