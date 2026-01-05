namespace Studim.Api.Features.Student.GetAll;

public static class GetAllMapper
{
    public static GetAllStudentsResponse ToGetAllStudentsResponse(this Domain.Student student)
        => new(
            student.Id,
            student.FirstName,
            student.LastName);

}
