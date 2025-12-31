using Studim.Api.Features.Student.Create;
using Studim.Api.Features.Student.Get;
using Studim.Api.Features.Student.Update;

namespace Studim.Api.Features.Student;

public static class StudentMapper
{
    #region ToDomain

    public static Domain.Student ToDomain(this CreateStudentRequest request) =>
        new()
        {
            FirstName = request.FirstName,
            LastName = request.LastName
        };

    public static Domain.Student ToDomain(this UpdateStudentRequest request, long id) =>
        new()
        {
            Id = id,
            FirstName = request.FirstName,
            LastName = request.LastName
        };
    
    #endregion
    
    #region ToResponse
    
    public static CreateStudentResponse ToResponse(this Domain.Student student) =>
        new(
            student.Id,
            student.FirstName,
            student.LastName);

    public static GetStudentResponse ToGetResponse(this Domain.Student student) =>
        new(
            student.Id,
            student.FirstName,
            student.LastName);

    public static UpdateStudentResponse ToUpdateResponse(this Domain.Student student) =>
        new(
            student.Id,
            student.FirstName,
            student.LastName);
    
    public static GetAllStudentsResponse ToGetResponse(this IEnumerable<Domain.Student> students) =>
        new(
            students.Select(s => s.ToGetResponse()));
    
    #endregion
}