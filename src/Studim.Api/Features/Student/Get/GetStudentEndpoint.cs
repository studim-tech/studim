using Studim.Api.Common;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.Get;

public static class GetStudentEndpoint
{
    public static void MapGetStudentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (
            [AsParameters] PaginationRequest pagination,
            IGetStudentHandler handler,
            CancellationToken ct) =>
        {
            var response = await handler.GetAllAsync(pagination, ct);
            return response.ToApiResult();
        })
        .WithName("GetAllStudents")
        .WithTags("Students")
        .Produces<GetAllStudentsResponse>();

        app.MapGet("/{id:long}", async (
            long id,
            IGetStudentHandler handler,
            CancellationToken ct) =>
        {
            var response = await handler.GetByIdAsync(id, ct);
            return response.ToApiResult();
        })
        .WithName("GetStudentById")
        .WithTags("Students")
        .Produces<GetStudentResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
