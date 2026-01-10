using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Student.GetById;

public static class GetByIdEndpoint
{
    public static void MapGetByIdEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{id:long}", async (
            [FromRoute] long id,
            [FromServices] IGetByIdHandler handler,
            CancellationToken ct) =>
        {
            var response = await handler.HandleAsync(id, ct);
            return response.ToApiResult();
        })
        .WithTags("Students")
        .Produces<StudentDetailResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
