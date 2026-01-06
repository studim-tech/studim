namespace Studim.Api.Features.Enrollment.Me.Get;

public static class GetMeMapper
{
    public static GetMeEnrollmentResponse ToResponse(this Domain.Enrollment enrollment)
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
