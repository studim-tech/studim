using Studim.Api.Domain;

namespace Studim.Api.Features.Student.GetStatus;

public static class GetStudentStatusMapper
{
    private static StatusHistoryResponse ToStatusHistoryResponse(this StudentStatusHistory history)
        => new(
            history.Id,
            history.FromStatus,
            history.ToStatus,
            history.CreatedAt);

    public static HistoryStatusesResponse ToHistoryStatusesResponse(
        this IEnumerable<StudentStatusHistory> histories)
        => new(histories.Select(h => h.ToStatusHistoryResponse()).ToList());

    public static AvailableStatusesResponse ToAvailableStatusesResponse(
        this IReadOnlyList<StudentStatus> statuses)
        => new(statuses);
}
