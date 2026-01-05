namespace Studim.Api.Features.Student.Me.Get;

public static class GetMeMapper
{
    public static GetResponse ToResponse(this Domain.Student student) => new(
        student.Id,
        student.FirstName,
        student.LastName,
        student.Status,
        student.StatusChangedAt,
        student.CreatedAt,
        student.UpdatedAt);
}
