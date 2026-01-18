using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.GetById;

public static class GetByIdEndpoint
{
    public static void MapGetByIdEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{studentId:long}", async (
            [FromRoute] long studentId,
            [FromServices] IGetByIdHandler handler,
            CancellationToken ct) =>
        {
            var response = await handler.HandleAsync(studentId, ct);
            return response.ToApiResult();
        })
        .WithTags("Students")
        .Produces<StudentDetailResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
