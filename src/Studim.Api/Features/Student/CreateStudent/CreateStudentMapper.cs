namespace Studim.Api.Features.Student.CreateStudent;

public static class CreateStudentMapper
{
    public static Domain.Student ToDomain(
        this CreateStudentRequest request,
        long userId) => Domain.Student.CreateFromInvitation(
            userId: userId,
            firstName: request.FirstName,
            lastName: request.LastName);

    public static CreateStudentResponse ToCreateStudentResponse(
        this Domain.Student student) => new(
            student.Id,
            student.FirstName,
            student.LastName);
}
