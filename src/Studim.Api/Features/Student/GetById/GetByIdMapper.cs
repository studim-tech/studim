namespace Studim.Api.Features.Student.GetById;

public static class GetByIdMapper
{
    public static GetByIdResponse ToResponse(this Domain.Student student)
        => new(
            student.Id,
            student.FirstName,
            student.LastName);
}
