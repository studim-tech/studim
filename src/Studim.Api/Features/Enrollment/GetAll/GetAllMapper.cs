namespace Studim.Api.Features.Enrollment.GetAll;

public static class GetAllMapper
{
    public static EnrollmentDto ToResponse(
        this Domain.Enrollment enrollment) => new(
            enrollment.Id,
            enrollment.Student!.Id,
            enrollment.Student!.FullName,
            enrollment.University!.Id,
            enrollment.University!.Name,
            enrollment.Status,
            enrollment.CreatedAt,
            enrollment.UpdatedAt,
            enrollment.StatusChangedAt);
}
