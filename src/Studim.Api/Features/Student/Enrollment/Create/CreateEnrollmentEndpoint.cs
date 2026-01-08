using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Enrollment;

namespace Studim.Api.Features.Student.Enrollment.Create;

public static class CreateEnrollmentEndpoint
{
    public static void MapCreateEnrollmentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/{studentId:long}/enrollments", async (
            [FromServices] ICreateEnrollmentHandler handler,
            [FromRoute] long studentId,
            [FromBody] EnrollmentCreateRequest request,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/enrollments/{result.Value.Id}" : null);
        })
        .WithTags("Students")
        .Produces<EnrollmentResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
