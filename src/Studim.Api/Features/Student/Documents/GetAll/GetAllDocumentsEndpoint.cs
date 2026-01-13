using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Document;

namespace Studim.Api.Features.Student.Documents.GetAll;

public static class GetAllDocumentsEndpoint
{
    public static void MapGetAllDocumentsEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("{studentId:long}/documents", async (
            [FromRoute] int studentId,
            [FromServices] IGetAllDocumentsHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, ct);
            return result.ToApiResult();
        })
        .WithTags("Students")
        .Produces<PaginatedResponse<DocumentDetailsListItem>>()
        .RequireAuthorization(AuthExtensions.Policies.CuratorOnly);
    }
}