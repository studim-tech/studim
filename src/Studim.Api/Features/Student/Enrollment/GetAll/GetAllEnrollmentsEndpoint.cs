using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Enrollment;

namespace Studim.Api.Features.Student.Enrollment.GetAll;

public static class GetAllEnrollmentsEndpoint
{
    public static void MapGetAllEnrollmentsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{studentId:long}/enrollments", async (
            [FromRoute] long studentId,
            [FromServices] IGetAllEnrollmentsHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, ct);
            return result.ToApiResult();
        })
        .WithTags("Students")
        .Produces<IEnumerable<EnrollmentListItem>>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
