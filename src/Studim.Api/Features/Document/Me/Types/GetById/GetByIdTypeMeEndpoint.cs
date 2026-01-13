using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.Me.Types.GetById;

public static class GetByIdTypeMeEndpoint
{
    public static void MapGetByIdTypeMeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/types/{typeId:long}/me", async (
            [FromRoute] long typeId,
            ClaimsPrincipal claims,
            [FromServices] IGetByIdTypeMeHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(claims, typeId, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .Produces<DocumentTypeForStudentResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound)
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
