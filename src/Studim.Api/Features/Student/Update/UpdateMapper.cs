namespace Studim.Api.Features.Student.Update;

public static class UpdateMapper
{
    public static UpdateStudentResponse ToUpdateStudentResponse(this Domain.Student student)
        => new(
            student.Id,
            student.FirstName,
            student.LastName);
}
