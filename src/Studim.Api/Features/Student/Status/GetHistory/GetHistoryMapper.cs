using Studim.Api.Domain;

namespace Studim.Api.Features.Student.Status.GetHistory;

public static class GetHistoryMapper
{
    public static StatusHistoryResponse ToResponse(
        this StudentStatusHistory history)
        => new(
            history.Id,
            history.FromStatus,
            history.ToStatus,
            history.CreatedAt);
}
