using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Type.Update;

public interface IUpdateTypeHandler
{
    /// <summary>
    /// Updates an existing document type.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<DocumentTypeResponse>> HandleAsync(
        long id,
        DocumentTypeUpdateRequest request,
        CancellationToken ct);
}

public class UpdateTypeHandler(
    IValidator<DocumentTypeUpdateRequest> validator,
    AppDbContext dbContext) : IUpdateTypeHandler
{
    public async Task<Result<DocumentTypeResponse>> HandleAsync(
        long id,
        DocumentTypeUpdateRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var documentType = await dbContext.DocumentTypes
            .FirstOrDefaultAsync(t => t.Id == id, ct);
        if (documentType is null)
            return DocumentErrors.TypeNotFound(id);

        documentType.Update(
            name: request.Name,
            code: request.Code,
            stage: request.Stage,
            deadlineAt: request.DeadlineAt,
            description: request.Description);
        
        await dbContext.SaveChangesAsync(ct);
        return documentType.ToResponse();
    }
}
