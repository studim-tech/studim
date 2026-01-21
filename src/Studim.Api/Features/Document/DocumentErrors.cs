using Studim.Api.Common.Result;
using Studim.Api.Domain;

namespace Studim.Api.Features.Document;

public static class DocumentErrors
{
    public static Error NotFound(long documentId) 
        => Error.NotFound($"Document with ID '{documentId}' was not found.");
    public static Error FileNotFound(long fileId) 
        => Error.NotFound($"Document file with ID '{fileId}' was not found.");
    public static Error DocumentAlreadyExists(string documentTypeCode) 
        => Error.Conflict($"A document of type '{documentTypeCode}' already exists for this student.");
    public static Error InvalidStateTransition(long documentId, DocumentState fromState, DocumentState toState) 
        => Error.Validation($"Invalid status transition for document ID '{documentId}': from '{fromState}' to '{toState}'.");
}