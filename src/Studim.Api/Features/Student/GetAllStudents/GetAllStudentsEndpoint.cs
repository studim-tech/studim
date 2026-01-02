using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.GetAllStudents;

public static class GetAllStudentsEndpoint
{
    public static void MapGetAllStudentsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (
            [AsParameters] PaginationRequest pagination,
            IGetAllStudentsHandler handler,
            CancellationToken ct) =>
        {
            var response = await handler.HandleAsync(pagination, ct);
            return response.ToApiResult();
        })
        .Produces<GetAllStudentsPaginatedResponse>();
    }
}
