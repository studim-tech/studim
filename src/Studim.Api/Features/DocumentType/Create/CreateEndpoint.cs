using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;

namespace Studim.Api.Features.DocumentType.Create;

public static class CreateEndpoint
{
    public static void MapCreateEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", async (
            [FromBody] DocumentTypeCreateRequest request,
            [FromServices] ICreateHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/document-types/{result.Value.Id}" : null);
        })
        .WithTags("DocumentTypes")
        .Produces<DocumentTypeResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status409Conflict)
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}
