namespace Studim.Api.Features.Document.GetAll;

public static class GetAllMapper
{
    public static GetAllDocumentsResponse ToResponse(this Domain.Document document)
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
            document.SizeInBytes,
            document.State,
            document.CreatedAt,
            document.UpdatedAt,
            document.StateChangedAt);
}
