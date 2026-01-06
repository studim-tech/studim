namespace Studim.Api.Features.Student.Enrollment.Create;

public static class CreateEnrollmentMapper
{
    public static CreateStudentEnrollmentResponse ToResponse(
        this Domain.Enrollment enrollment) => new(
            enrollment.Id,
            enrollment.StudentId,
            enrollment.UniversityId,
            enrollment.Status,
            enrollment.CreatedAt);

    public static Domain.Enrollment ToDomain(
        this CreateStudentEnrollmentRequest request,
        long studentId) => Domain.Enrollment.Create(
            studentId: studentId,
            universityId: request.UniversityId);
}
