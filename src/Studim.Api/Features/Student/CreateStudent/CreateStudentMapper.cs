namespace Studim.Api.Features.Student.CreateStudent;

public static class CreateStudentMapper
{
    public static Domain.Student ToDomain(
        this CreateStudentRequest request,
        long invitationId)
        => Domain.Student.CreateFromInvitation(
            email: request.Email,
            firstName: request.FirstName,
            lastName: request.LastName,
            invitationId: invitationId);

    public static CreateStudentResponse ToCreateStudentResponse(this Domain.Student student)
        => new(
            student.Id,
            student.Email,
            student.FirstName,
            student.LastName);
}
