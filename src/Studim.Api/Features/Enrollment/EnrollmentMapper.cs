using Studim.Api.Domain;

namespace Studim.Api.Features.Enrollment;

public static class EnrollmentMapper
{
    #region Response Mappings

    public static Domain.Enrollment ToDomain(this EnrollmentCreateRequest request, long studentId)
        => Domain.Enrollment.Create(
            studentId,
            request.SpecializationId);
     
    public static EnrollmentResponse ToResponse(this Domain.Enrollment enrollment)
        => new(
            enrollment.Id,
            enrollment.StudentId,
            enrollment.SpecializationId,
            enrollment.Status,
            enrollment.CreatedAt,
            enrollment.UpdatedAt,
            enrollment.StatusChangedAt);

    public static EnrollmentDetailResponse ToDetailResponse(this Domain.Enrollment enrollment)
        => new(
            enrollment.Id,
            enrollment.StudentId,
            enrollment.SpecializationId,
            enrollment.Specialization?.Name,
            enrollment.Specialization!.UniversityId,
            enrollment.Specialization.University?.Name,
            enrollment.Status,
            enrollment.CreatedAt,
            enrollment.UpdatedAt,
            enrollment.StatusChangedAt);

    public static EnrollmentListItem ToListItem(this Domain.Enrollment enrollment)
        => new(
            enrollment.Id,
            enrollment.Student!.Id,
            enrollment.Student!.FullName,
            enrollment.Specialization!.Id,
            enrollment.Specialization!.Name,
            enrollment.Status,
            enrollment.CreatedAt,
            enrollment.UpdatedAt,
            enrollment.StatusChangedAt);

    #endregion

    #region Status History Mappings

    public static EnrollmentStatusHistoryItem ToHistoryItem(this EnrollmentStatusHistory history)
        => new(
            history.Id,
            history.FromStatus,
            history.ToStatus,
            history.CreatedAt);

    #endregion
}
