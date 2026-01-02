using Studim.Api.Domain;

namespace Studim.Api.Features.Document.GetState;

public static class GetDocumentStateMapper
{
    public static GetAvailableStatesResponse ToGetAvailableStatesResponse(
        this IReadOnlyList<DocumentState> states)
        => new(states);
    
    public static StateHistoryResponse ToStateHistoryResponse(
        this DocumentStateHistory history)
        => new(
            history.Id,
            history.FromState,
            history.ToState,
            history.CreatedAt);
    
    public static GetHistoryStatesResponse ToHistoryStatesResponse(
        this IEnumerable<DocumentStateHistory> histories)
        => new(histories.Select(h => h.ToStateHistoryResponse()).ToList());
}
