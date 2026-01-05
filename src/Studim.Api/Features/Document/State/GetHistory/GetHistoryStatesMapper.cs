using Studim.Api.Domain;

namespace Studim.Api.Features.Document.State.GetHistory;

public static class GetHistoryStatesMapper 
{
    public static StateHistoryResponse ToResponse(
        this DocumentStateHistory history)
        => new(
            history.Id,
            history.FromState,
            history.ToState,
            history.CreatedAt);
}