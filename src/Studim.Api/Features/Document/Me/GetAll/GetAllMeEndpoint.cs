using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.Document.Me.GetAll;

public static class GetAllMeEndpoint
{
    public static void MapGetAllMeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/me", async (
            [FromServices] IGetAllMeHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, ct);
            return result.ToApiResult();
        })
        .WithTags("Document")
        .Produces<PaginatedResponse<DocumentListItem>>()
        .RequireAuthorization(AuthExtensions.Policies.StudentOnly);
    }
}