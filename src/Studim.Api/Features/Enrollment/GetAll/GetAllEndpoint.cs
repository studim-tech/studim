using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Enrollment.GetAll;

public static class GetAllEndpoint
{
    public static void MapGetAllEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", async (
            [AsParameters] PaginationRequest pagination,
            [FromQuery] string? filter,
            [FromServices] IGetAllHandler handler,
            CancellationToken cancellationToken) =>
        {
            var response = await handler.HandleAsync(pagination, filter, cancellationToken);
            return response.ToApiResult();
        })
        .WithTags("Enrollments")
        .Produces<PaginatedResponse<EnrollmentListItem>>()
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
