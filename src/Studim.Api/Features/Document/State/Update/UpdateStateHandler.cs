using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.State.Update;

public record UpdateStateRequest(
    DocumentState State);

public record UpdateStateResponse(
    long Id,
    DocumentState State,
    DateTime? UpdatedAt);

public interface IUpdateStateHandler
{
    /// <summary>
    /// Updates the state of an existing student document.
    /// </summary>
    /// <param name="documentId"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<UpdateStateResponse>> HandleAsync(
        long documentId,
        UpdateStateRequest request,
        CancellationToken ct);
}

public class UpdateStateHandler(
    IValidator<UpdateStateRequest> validator,
    AppDbContext dbContext) : IUpdateStateHandler
{
    public async Task<Result<UpdateStateResponse>> HandleAsync(
        long documentId,
        UpdateStateRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();
        
        //improvement: we do not need load whole state history here
        var document = await dbContext.Documents
                .Include(d => d.StateHistory)
            .FirstOrDefaultAsync(d => d.Id == documentId, ct);
        if (document is null)
            return DocumentErrors.DocumentNotFound(documentId);

        var previousState = document.State;
        if (!document.ChangeState(request.State))
            return DocumentErrors.InvalidStateTransition(documentId, previousState, request.State);

        await dbContext.SaveChangesAsync(ct);
        return document.ToResponse();
    }
}
