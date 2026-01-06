using Studim.Api.Domain;

namespace Studim.Api.Features.Enrollment.Status.GetHistory;

public static class GetHistoryMapper
{
    public static EnrollmentStatusHistoryResponse ToResponse(
        this EnrollmentStatusHistory history)
        => new(
            history.Id,
            history.FromStatus,
            history.ToStatus,
            history.CreatedAt);
}
