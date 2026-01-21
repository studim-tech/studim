using Studim.Api.Common.Result;

namespace Studim.Api.Features.DocumentType;

public static class DocumentTypeErrors
{
    public static Error NotFound(long id) 
        => Error.NotFound($"Document type with ID '{id}' was not found.");
    
    public static Error CodeExists(string code) 
        => Error.Conflict($"Document type with code '{code}' already exists.");
}
