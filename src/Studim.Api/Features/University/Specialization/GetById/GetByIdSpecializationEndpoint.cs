using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.University.Specialization.GetById;

public static class GetByIdSpecializationEndpoint
{
    public static void MapGetByIdSpecializationEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/specializations/{id:long}", async (
            [FromRoute] long id,
            [FromServices] IGetByIdSpecializationHandler handler,
            CancellationToken cancellationToken) =>
        {
            var specialization = await handler.HandleAsync(id, cancellationToken);
            return specialization.ToApiResult();
        })
        .WithTags("Universities")
        .Produces<GetByIdSpecializationResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
