using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.GetAllStudents;

public static class GetAllStudentsEndpoint
{
    public static void MapGetAllStudentsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (
            [AsParameters] PaginationRequest pagination,
            [FromQuery] string? filter,
            [FromServices] IGetAllStudentsHandler handler,
            CancellationToken ct) =>
        {
            var response = await handler.HandleAsync(pagination, filter, ct);
            return response.ToApiResult();
        })
        .Produces<PaginatedResponse<GetAllStudentsResponse>>();
    }
}
