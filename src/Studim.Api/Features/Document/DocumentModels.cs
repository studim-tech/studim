using Studim.Api.Domain;

namespace Studim.Api.Features.Document;

#region Document

public record DocumentListItem(
    long Id,
    long StudentId,
    string? StudentFirstName,
    string? StudentLastName,
    long TypeId,
    string? TypeName,
    string? TypeCode,
    string FileName,
    string ContentType,
    string BlobUri,
    long SizeInBytes,
    DocumentState State,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StateChangedAt);

public record DocumentUploadRequest(
    long TypeId,
    IFormFile File);

public record DocumentResponse(
    long Id,
    long StudentId,
    long TypeId,
    string FileName,
    string ContentType,
    string BlobUri,
    long SizeInBytes,
    DocumentState State,
    DateTime CreatedAt);

public record DocumentDownloadResponse(
    long Id,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string DownloadUrl);

#endregion

#region DocumentState

public record DocumentStateUpdateRequest(
    DocumentState State);

public record DocumentStateUpdateResponse(
    long Id,
    DocumentState State,
    DateTime? UpdatedAt);

public record DocumentStateNextResponse(
    IReadOnlyList<DocumentState> States);

public record DocumentStateHistoryItem(
    long Id,
    DocumentState FromStatus,
    DocumentState ToStatus,
    DateTime CreatedAt);

public record DocumentStateHistoryResponse(
    IReadOnlyList<DocumentStateHistoryItem> History);

#endregion

#region DocumentType

public record DocumentTypeCreateRequest(
    string Name,
    string Code,
    string? Description);

public record DocumentTypeUpdateRequest(
    string Name,
    string? Description);

public record DocumentTypeResponse(
    long Id,
    string Name,
    string Code,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record DocumentTypeListItem(
    long Id,
    string Name,
    string Code,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

#endregion
