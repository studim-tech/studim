using Microsoft.AspNetCore.Mvc;
using Studim.Api.Common.Result;

namespace Studim.Api.Features.Student.CreateStudent;

public static class CreateStudentEndpoint
{
    public static void MapCreateStudentEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/{invitationToken}", async (
            [FromRoute] string invitationToken,
            [FromBody] CreateStudentRequest request, 
            [FromServices] ICreateStudentHandler handler,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            // var userId = httpContext.GetUserId();
            long userId = 0; // Temporary until authentication is implemented
            
            var result = await handler.HandleAsync(invitationToken, userId, request, ct);
            return result.ToApiResult(
                createdUri: result.IsSuccess ? $"/students/{result.Value.Id}" : null);
        })
        .Produces<CreateStudentResponse>(StatusCodes.Status201Created)
        .Produces<ProblemResponse>(StatusCodes.Status400BadRequest)
        .Produces<ProblemResponse>(StatusCodes.Status404NotFound);
    }
}