using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Enrollment.GetById;

public static class GetByIdEndpoint
{
    public static void MapGetByIdEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{id:long}", async (
            [FromRoute] long id,
            [FromServices] IGetByIdHandler handler,
            CancellationToken cancellationToken) =>
        {
            var enrollment = await handler.HandleAsync(id, cancellationToken);
            return enrollment.ToApiResult();
        })
        .WithTags("Enrollments")
        .Produces<GetByIdEnrollmentResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
