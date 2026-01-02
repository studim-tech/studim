namespace Studim.Api.Features.Student.UpdateStudent;

public static class UpdateStudentMapper
{
    public static UpdateStudentResponse ToUpdateStudentResponse(this Domain.Student student)
        => new(
            student.Id,
            student.Email,
            student.FirstName,
            student.LastName);
}
