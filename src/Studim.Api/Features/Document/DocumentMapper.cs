using Studim.Api.Common.Interfaces;
using Studim.Api.Domain;
using Studim.Api.Features.DocumentType;
using Studim.Api.Features.Student;

namespace Studim.Api.Features.Document;

public static class DocumentMapper
{
    #region DocumentFile

    public static async Task<DocumentFileResponse> ToResponseAsync(
        this DocumentFile file,
        IFileStorage fileStorage,
        CancellationToken ct = default)
    {
        var downloadUrl = await fileStorage.GetPresignedUrlAsync(
            file.BlobUri,
            TimeSpan.FromMinutes(15),
            ct);

        return new DocumentFileResponse(
            file.Id,
            file.FileName,
            file.ContentType,
            file.SizeInBytes,
            downloadUrl);
    }

    #endregion

    #region Document

    public static async Task<DocumentDetailsListItem> ToDetailsListItemAsync(
        this Domain.Document document,
        IFileStorage fileStorage,
        CancellationToken ct = default)
    {
        var files = new List<DocumentFileResponse>();
        foreach (var file in document.Files)
        {
            files.Add(await file.ToResponseAsync(fileStorage, ct));
        }

        return new DocumentDetailsListItem(
            document.Id,
            document.Type!.ToResponse(),
            document.State,
            document.CreatedAt,
            document.UpdatedAt,
            document.StateChangedAt,
            files);
    }
    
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

    public static async Task<DocumentResponse> ToResponseAsync(
        this Domain.Document document,
        IFileStorage fileStorage,
        CancellationToken ct = default)
    {
        var files = new List<DocumentFileResponse>();
        foreach (var file in document.Files)
        {
            files.Add(await file.ToResponseAsync(fileStorage, ct));
        }

        return new DocumentResponse(
            document.Id,
            document.StudentId,
            document.TypeId,
            document.State,
            document.CreatedAt,
            document.UpdatedAt,
            files);
    }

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
}
