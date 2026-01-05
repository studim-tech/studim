namespace Studim.Api.Features.Student.GetById;

public static class GetByIdMapper
{
    public static GetByIdResponse ToGetStudentResponse(this Domain.Student student)
        => new(
            student.Id,
            student.FirstName,
            student.LastName);
}
