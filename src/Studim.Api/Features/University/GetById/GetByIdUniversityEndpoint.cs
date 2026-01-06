using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.University.GetById;

public static class GetByIdUniversityEndpoint
{
    public static void MapGetByIdUniversityEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{id:long}", async (
            [FromRoute] long id,
            [FromServices] IGetByIdUniversityHandler handler,
            CancellationToken cancellationToken) =>
        {
            var university = await handler.HandleAsync(id, cancellationToken);
            return university.ToApiResult();
        })
        .WithTags("Universities")
        .Produces<GetByIdUniversityResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
