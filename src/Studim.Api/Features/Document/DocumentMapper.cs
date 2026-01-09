using Studim.Api.Domain;

namespace Studim.Api.Features.Document;

public static class DocumentMapper
{
    #region Document

    public static DocumentListItem ToListItem(this Domain.Document document)
        => new(
            document.Id,
            document.StudentId,
            document.Student?.FirstName,
            document.Student?.LastName,
            document.TypeId,
            document.Type?.Name,
            document.Type?.Code,
            document.FileName,
            document.ContentType,
            document.BlobUri,
            document.SizeInBytes,
            document.State,
            document.CreatedAt,
            document.UpdatedAt,
            document.StateChangedAt);

    public static DocumentResponse ToResponse(this Domain.Document document)
        => new(
            document.Id,
            document.StudentId,
            document.TypeId,
            document.FileName,
            document.ContentType,
            document.BlobUri,
            document.SizeInBytes,
            document.State,
            document.CreatedAt);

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
            type.Description,
            type.CreatedAt,
            type.UpdatedAt);

    public static DocumentTypeListItem ToListItem(this DocumentType type)
        => new(
            type.Id,
            type.Name,
            type.Code,
            type.Description,
            type.CreatedAt,
            type.UpdatedAt);

    #endregion
}
