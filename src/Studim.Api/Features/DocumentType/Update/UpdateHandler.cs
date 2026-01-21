using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.DocumentType.Update;

public interface IUpdateHandler
{
    Task<Result<DocumentTypeResponse>> HandleAsync(
        long id,
        DocumentTypeUpdateRequest request,
        CancellationToken ct);
}

public class UpdateHandler(
    IValidator<DocumentTypeUpdateRequest> validator,
    AppDbContext dbContext) : IUpdateHandler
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
            return DocumentTypeErrors.NotFound(id);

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
