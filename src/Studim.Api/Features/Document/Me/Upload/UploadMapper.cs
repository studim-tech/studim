namespace Studim.Api.Features.Document.Me.Upload;

public static class UploadMapper
{
    public static UploadResponse ToResponse(this Domain.Document document)
        => new(
            document.Id,
            document.StudentId,
            document.TypeId,
            document.FileName,
            document.ContentType,
            document.SizeInBytes,
            document.State,
            document.CreatedAt);
}
