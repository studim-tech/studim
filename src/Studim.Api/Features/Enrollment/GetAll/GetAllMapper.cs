namespace Studim.Api.Features.Enrollment.GetAll;

public static class GetAllMapper
{
    public static EnrollmentDto ToResponse(
        this Domain.Enrollment enrollment) => new(
            enrollment.Id,
            enrollment.StudentId,
            enrollment.UniversityId,
            enrollment.Status,
            enrollment.CreatedAt,
            enrollment.UpdatedAt,
            enrollment.StatusChangedAt);
}
