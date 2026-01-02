using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.CreateType;

public record CreateDocumentTypeRequest(
    string Name,
    string Code,
    string? Description);

public record CreateDocumentTypeResponse(
    long Id,
    string Name,
    string Code,
    string? Description,
    DateTime CreatedAt);

public interface ICreateDocumentTypeHandler
{
    /// <summary>
    /// Creates a new document type.
    /// </summary>
    Task<Result<CreateDocumentTypeResponse>> HandleAsync(
        CreateDocumentTypeRequest request,
        CancellationToken ct);
}

public class CreateDocumentTypeHandler(
    IValidator<CreateDocumentTypeRequest> validator,
    AppDbContext dbContext) : ICreateDocumentTypeHandler
{
    public async Task<Result<CreateDocumentTypeResponse>> HandleAsync(
        CreateDocumentTypeRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        
        var codeExists = await dbContext.DocumentTypes
            .AnyAsync(t => t.Code == normalizedCode, ct);
        
        if (codeExists)
            return DocumentErrors.DocumentTypeCodeExists(normalizedCode);

        var documentType = DocumentType.Create(
            name: request.Name,
            code: request.Code,
            description: request.Description);

        dbContext.DocumentTypes.Add(documentType);
        await dbContext.SaveChangesAsync(ct);

        return documentType.ToCreateDocumentTypeResponse();
    }
}
