using Studim.Api.Domain;

namespace Studim.Api.Features.Document.UpdateState;

public static class UpdateDocumentStateMapper
{
    public static UpdateDocumentStateResponse ToUpdateDocumentStateResponse(this StudentDocument document)
        => new(
            document.Id,
            document.State,
            document.UpdatedAt);
}
