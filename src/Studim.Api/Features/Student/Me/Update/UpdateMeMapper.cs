namespace Studim.Api.Features.Student.Me.Update;

public static class UpdateMeMapper
{
    public static UpdateMeStudentResponse ToResponse(this Domain.Student student)
        => new(
            Id: student.Id,
            FirstName: student.FirstName,
            LastName: student.LastName
        );
}