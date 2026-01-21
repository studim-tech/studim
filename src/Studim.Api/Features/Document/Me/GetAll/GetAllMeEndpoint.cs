using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Document.Me.GetAll;

public static class GetAllMeEndpoint
{
    public static void MapGetAllMeDocumentsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/me", async (
            [FromServices] IGetAllMeDocumentsHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(httpContext.User, ct);
            return result.ToApiResult();
        })
        .WithTags("Me")
        .Produces<IEnumerable<DocumentDetailsListItem>>()
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden);
    }
}