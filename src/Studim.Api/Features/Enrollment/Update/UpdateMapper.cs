namespace Studim.Api.Features.Enrollment.Update;

public static class UpdateMapper
{
    public static UpdateEnrollmentResponse ToResponse(this Domain.Enrollment enrollment)
        => new(
            enrollment.Id,
            enrollment.StudentId,
            enrollment.UniversityId,
            enrollment.Status,
            enrollment.CreatedAt,
            enrollment.UpdatedAt,
            enrollment.StatusChangedAt);
}
