using Studim.Api.Domain;

namespace Studim.Api.Features.Document.GetState;

public static class GetDocumentStateMapper
{
    public static GetAvailableStatesResponse ToGetAvailableStatesResponse(
        this IReadOnlyList<DocumentState> states)
        => new(states);
}
