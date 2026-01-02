namespace Studim.Api.Features.Student.GetStudent;

public static class GetStudentMapper
{
    public static GetStudentResponse ToGetStudentResponse(this Domain.Student student)
        => new(
            student.Id,
            student.Email,
            student.FirstName,
            student.LastName);
}
