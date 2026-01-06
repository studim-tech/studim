namespace Studim.Api.Features.Enrollment.Status.Update;

public static class UpdateStatusMapper
{
    public static UpdateEnrollmentStatusResponse ToStatusResponse(
        this Domain.Enrollment enrollment) => new(
            enrollment.Id,
            enrollment.StudentId,
            enrollment.UniversityId,
            enrollment.Status,
            enrollment.CreatedAt,
            enrollment.UpdatedAt,
            enrollment.StatusChangedAt);
}
