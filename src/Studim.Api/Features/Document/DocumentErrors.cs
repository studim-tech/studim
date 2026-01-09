using Studim.Api.Common.Result;
using Studim.Api.Domain;

namespace Studim.Api.Features.Document;

public static class DocumentErrors
{
    public static Error StudentNotFound() 
        => Error.NotFound($"Student was not found.");
    public static Error EmptyFile() 
        => Error.Validation("Uploaded file is empty.");
    public static Error DocumentNotFound(long documentId) 
        => Error.NotFound($"Document with ID '{documentId}' was not found.");
    public static Error BlobNotFound(long blobId) 
        => Error.NotFound($"Document blob with ID '{blobId}' was not found.");
    public static Error RequirementNotFound(long requirementId) 
        => Error.NotFound($"Document requirement with ID '{requirementId}' was not found.");
    public static Error DocumentTypeNotFound(long typeId) 
        => Error.NotFound($"Document type with ID '{typeId}' was not found.");
    public static Error DocumentTypeCodeExists(string code) 
        => Error.Conflict($"Document type with code '{code}' already exists.");
    public static Error InvalidStateTransition(long documentId, DocumentState fromState, DocumentState toState) 
        => Error.Validation($"Invalid state transition for document ID '{documentId}': from '{fromState}' to '{toState}'.");
    public static Error DocumentAlreadyExists(long studentId, long requirementId) 
        => Error.Conflict($"Student '{studentId}' already has a document for requirement '{requirementId}'.");
    public static Error NoFilesProvided() 
        => Error.Validation("At least one file must be provided.");
    public static Error FileTooLarge(string fileName, long maxSizeBytes)
        => Error.Validation($"File '{fileName}' exceeds maximum size of {maxSizeBytes / 1024 / 1024}MB.");
    public static Error InvalidFileType(string fileName, string contentType)
        => Error.Validation($"File '{fileName}' has invalid content type '{contentType}'.");
}