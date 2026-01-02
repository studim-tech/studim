using Studim.Api.Domain;

namespace Studim.Api.Features.Student.UpdateStatus;

public static class UpdateStudentStatusMapper
{
    public static UpdateStatusResponse ToUpdateStatusResponse(
        this Domain.Student student,
        StudentStatus previousStatus,
        IReadOnlyList<StudentStatus> allowedNextStatuses)
        => new(
            StudentId: student.Id,
            PreviousStatus: previousStatus,
            CurrentStatus: student.Status,
            AllowedNextStatuses: allowedNextStatuses);
}
