using System.Security.Claims;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.Me.Types.GetAll;

public static class GetAllTypesMeEndpoint
{
    public static void MapGetAllTypesMeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/types/me", async (
            ClaimsPrincipal claims,
            IGetAllTypesMeHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(claims, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .Produces<IReadOnlyList<DocumentTypeForStudentResponse>>()
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}
