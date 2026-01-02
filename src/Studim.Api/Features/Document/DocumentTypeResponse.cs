using Studim.Api.Domain;

namespace Studim.Api.Features.Document;

/// <summary>
/// Shared DTO for document type (embedded in other responses)
/// </summary>
public record DocumentTypeResponse(
    long Id,
    string Name,
    string Code,
    string? Description);

/// <summary>
/// Full document type response with timestamps (for GetById and GetAll)
/// </summary>
public record DocumentTypeDetailResponse(
    long Id,
    string Name,
    string Code,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public static class DocumentTypeMapper
{
    public static DocumentTypeResponse? ToDocumentTypeResponse(this DocumentType? type)
        => type is null
            ? null
            : new DocumentTypeResponse(type.Id, type.Name, type.Code, type.Description);
    
    public static DocumentTypeDetailResponse ToDocumentTypeDetailResponse(this DocumentType type)
        => new(type.Id, type.Name, type.Code, type.Description, type.CreatedAt, type.UpdatedAt);
}
