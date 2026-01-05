using Studim.Api.Domain;

namespace Studim.Api.Features.Student.Status.Update;

public static class UpdateStatusMapper
{
    public static UpdateResponse ToResponse(
        this Domain.Student student,
        StudentStatus previousStatus,
        IReadOnlyList<StudentStatus> allowedNextStatuses)
        => new(
            StudentId: student.Id,
            PreviousStatus: previousStatus,
            CurrentStatus: student.Status,
            AllowedNextStatuses: allowedNextStatuses);
}
