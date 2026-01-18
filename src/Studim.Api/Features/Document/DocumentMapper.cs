using Studim.Api.Domain;
using Studim.Api.Features.Student;

namespace Studim.Api.Features.Document;

public static class DocumentMapper
{
    #region DocumentFile

    public static DocumentFileResponse ToResponse(this DocumentFile file)
        => new(
            file.Id,
            file.DocumentId,
            file.FileName,
            file.ContentType,
            file.SizeInBytes,
            file.BlobUri,
            file.CreatedAt);

    #endregion

    #region Document

    public static DocumentDetailsListItem ToDetailsListItem(this Domain.Document document)
        => new(
            document.Id,
            document.Type!.ToResponse(),
            document.State,
            document.CreatedAt,
            document.UpdatedAt,
            document.StateChangedAt,
            document.Files.Select(f => f.ToResponse()).ToList());
    
    public static DocumentListItem ToListItem(this Domain.Document document)
        => new(
            document.Id,
            document.Student!.ToResponse(),
            document.Type!.ToResponse(),
            document.State,
            document.Files.Count,
            document.CreatedAt,
            document.UpdatedAt,
            document.StateChangedAt);

    public static DocumentResponse ToResponse(this Domain.Document document)
        => new(
            document.Id,
            document.StudentId,
            document.TypeId,
            document.State,
            document.CreatedAt,
            document.UpdatedAt,
            document.Files.Select(f => f.ToResponse()).ToList());

    #endregion

    #region DocumentState

    public static DocumentStateUpdateResponse ToStateUpdateResponse(this Domain.Document document)
        => new(
            document.Id,
            document.State,
            document.UpdatedAt);

    public static DocumentStateHistoryItem ToHistoryItem(this DocumentStateHistory history)
        => new(
            history.Id,
            history.FromState,
            history.ToState,
            history.CreatedAt);

    #endregion

    #region DocumentType

    public static DocumentTypeResponse ToResponse(this DocumentType type)
        => new(
            type.Id,
            type.Name,
            type.Code,
            type.Stage,
            type.Description,
            type.DeadlineAt,
            type.CreatedAt,
            type.UpdatedAt);

    public static DocumentTypeListItem ToListItem(this DocumentType type)
        => new(
            type.Id,
            type.Name,
            type.Code,
            type.Stage,
            type.Description,
            type.DeadlineAt,
            type.CreatedAt,
            type.UpdatedAt);

    /// <summary>
    /// Maps a document type with student's document to a response.
    /// </summary>
    public static DocumentTypeForStudentResponse ToForStudentResponse(
        this DocumentType type,
        Domain.Document? studentDocument)
    {
        return new DocumentTypeForStudentResponse(
            type.Id,
            type.Name,
            type.Code,
            type.Stage,
            type.Description,
            type.DeadlineAt,
            studentDocument?.ToResponse());
    }

    #endregion
}
