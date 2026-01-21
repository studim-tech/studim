using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.DocumentType.Create;

public interface ICreateHandler
{
    Task<Result<DocumentTypeResponse>> HandleAsync(
        DocumentTypeCreateRequest request,
        CancellationToken ct);
}

public class CreateHandler(
    IValidator<DocumentTypeCreateRequest> validator,
    AppDbContext dbContext) : ICreateHandler
{
    public async Task<Result<DocumentTypeResponse>> HandleAsync(
        DocumentTypeCreateRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var codeExists = await dbContext.DocumentTypes
            .AnyAsync(t => t.Code == normalizedCode, ct);
        if (codeExists)
            return DocumentTypeErrors.CodeExists(normalizedCode);

        var documentType = Domain.DocumentType.Create(
            name: request.Name,
            code: request.Code,
            stage: request.Stage,
            deadlineAt: request.DeadlineAt,
            description: request.Description);

        dbContext.DocumentTypes.Add(documentType);
        await dbContext.SaveChangesAsync(ct);

        return documentType.ToResponse();
    }
}
