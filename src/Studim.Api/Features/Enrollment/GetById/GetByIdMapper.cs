namespace Studim.Api.Features.Enrollment.GetById;

public static class GetByIdMapper
{
    public static GetByIdEnrollmentResponse ToResponse(
        this Domain.Enrollment enrollment) => new(
            enrollment.Id,
            enrollment.StudentId,
            enrollment.UniversityId,
            enrollment.Status,
            enrollment.CreatedAt,
            enrollment.UpdatedAt,
            enrollment.StatusChangedAt);
}
