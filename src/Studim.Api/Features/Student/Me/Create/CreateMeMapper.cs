namespace Studim.Api.Features.Student.Me.Create;

public static class CreateMeMapper
{
    public static Domain.Student ToDomain(
        this CreateRequest request,
        long userId) => Domain.Student.CreateFromInvitation(
            userId: userId,
            firstName: request.FirstName,
            lastName: request.LastName);

    public static CreateResponse ToResponse(
        this Domain.Student student) => new(
            student.Id,
            student.FirstName,
            student.LastName);
}
