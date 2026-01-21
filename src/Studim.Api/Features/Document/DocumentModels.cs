using Studim.Api.Domain;
using Studim.Api.Features.DocumentType;
using Studim.Api.Features.Student;

namespace Studim.Api.Features.Document;

#region DocumentFile

public record DocumentFileResponse(
    long Id,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string DownloadUrl);

public record DocumentFileUploadRequest(
    IFormFileCollection Files);

/// <summary>
/// Request for curators to create a document with initial state.
/// </summary>
public record CreateDocumentDetailedRequest(
    long StudentId,
    long TypeId,
    DocumentState State,
    IFormFileCollection Files);

/// <summary>
/// Request for students to submit or update their document (re-upload files).
/// </summary>
public record CreateDocumentRequest(
    long TypeId,
    IFormFileCollection Files);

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
