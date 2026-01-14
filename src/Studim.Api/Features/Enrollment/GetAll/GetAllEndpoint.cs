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
            [FromQuery] string? searchTerm,
            [FromServices] IGetAllHandler handler,
            CancellationToken cancellationToken) =>
        {
            var response = await handler.HandleAsync(pagination, filter, searchTerm, cancellationToken);
            return response.ToApiResult();
        })
        .WithTags("Enrollments")
        .Produces<PaginatedResponse<EnrollmentListItem>>()
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
