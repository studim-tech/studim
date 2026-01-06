using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.University.Specialization.GetAll;

public static class GetAllSpecializationsEndpoint
{
    public static void MapGetAllSpecializationsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{universityId:long}/specializations", async (
            [FromRoute] long universityId,
            [FromServices] IGetAllSpecializationsHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(universityId, ct);
            return result.ToApiResult();
        })
        .WithTags("Universities")
        .Produces<IEnumerable<GetUniversitySpecializationResponse>>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
