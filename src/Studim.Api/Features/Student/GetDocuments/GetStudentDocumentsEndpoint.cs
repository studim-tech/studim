using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.GetDocuments;

public static class GetStudentDocumentsEndpoint
{
    public static void MapGetStudentDocumentsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/{studentId:long}/documents", async (
            [FromRoute] long studentId, 
            [FromServices] IGetStudentDocumentsHandler handler, 
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(studentId, ct);
            return result.ToApiResult();
        })
        .Produces<GetStudentDocumentsResponse>()
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}
