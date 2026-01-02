using Studim.Api.Common.Pagination;

namespace Studim.Api.Features.Student.GetAllStudents;

public static class GetAllStudentsMapper
{
    public static GetAllStudentsResponse ToGetAllStudentsResponse(this Domain.Student student)
        => new(
            student.Id,
            student.Email,
            student.FirstName,
            student.LastName);

    public static GetAllStudentsPaginatedResponse ToGetAllStudentsPaginatedResponse(
        this PaginatedResponse<GetAllStudentsResponse> result)
        => new(result.Items, result.Pagination);
}
