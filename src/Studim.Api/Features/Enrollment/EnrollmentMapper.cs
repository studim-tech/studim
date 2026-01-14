using Studim.Api.Domain;
using Studim.Api.Features.Student;
using Studim.Api.Features.University;
using Studim.Api.Features.University.Specialization.Create;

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
            enrollment.Specialization!.ToResponse(),
            enrollment.Specialization!.University!.ToResponse(),
            enrollment.Status,
            enrollment.CreatedAt,
            enrollment.UpdatedAt,
            enrollment.StatusChangedAt);

    public static EnrollmentListItem ToListItem(this Domain.Enrollment enrollment)
        => new(
            enrollment.Id,
            enrollment.Specialization!.ToResponse(),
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
