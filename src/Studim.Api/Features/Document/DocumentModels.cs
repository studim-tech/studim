using Studim.Api.Domain;
using Studim.Api.Features.Student;

namespace Studim.Api.Features.Document;

#region DocumentFile

public record DocumentFileResponse(
    long Id,
    long DocumentId,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string BlobUri,
    DateTime CreatedAt);

public record DocumentFileDownloadResponse(
    long Id,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string DownloadUrl);

#endregion

#region Document

public record DocumentDetailsListItem(
    long Id,
    DocumentTypeResponse Type,
    DocumentState State,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StateChangedAt,
    IReadOnlyList<DocumentFileResponse> Files);

public record DocumentListItem(
    long Id,
    StudentResponse Student,
    DocumentTypeResponse Type,
    DocumentState State,
    int FileCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StateChangedAt);

public record DocumentUploadRequest(
    long TypeId,
    IFormFileCollection Files);

public record DocumentResponse(
    long Id,
    long StudentId,
    long TypeId,
    DocumentState State,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<DocumentFileResponse> Files);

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
    string Stage,
    string? Description,
    DateOnly? DeadlineAt);

public record DocumentTypeUpdateRequest(
    string? Name,
    string? Code,
    string? Stage,
    string? Description,
    DateOnly? DeadlineAt);

public record DocumentTypeResponse(
    long Id,
    string Name,
    string Code,
    string Stage,
    string? Description,
    DateOnly? DeadlineAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record DocumentTypeListItem(
    long Id,
    string Name,
    string Code,
    string Stage,
    string? Description,
    DateOnly? DeadlineAt,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>
/// Response for student's document type with document and files.
/// Used in "me" endpoint to show document submission status per type.
/// </summary>
public record DocumentTypeForStudentResponse(
    long Id,
    string Name,
    string Code,
    string Stage,
    string? Description,
    DateOnly? DeadlineAt,
    DocumentResponse? Document);

#endregion
