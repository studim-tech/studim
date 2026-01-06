namespace Studim.Api.Features.Student.Enrollment.GetAll;

public static class GetAllEnrollmentsMapper
{
    public static GetStudentEnrollmentResponse ToResponse(this Domain.Enrollment enrollment)
        => new(
            enrollment.Id,
            enrollment.StudentId,
            enrollment.UniversityId,
            enrollment.University?.Name,
            enrollment.Status,
            enrollment.CreatedAt,
            enrollment.UpdatedAt,
            enrollment.StatusChangedAt);
}
