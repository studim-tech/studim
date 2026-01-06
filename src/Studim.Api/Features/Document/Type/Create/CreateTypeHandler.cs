using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Type.Create;

public record CreateTypeRequest(
    string Name,
    string Code,
    string? Description);

public record CreateTypeResponse(
    long Id,
    string Name,
    string Code,
    string? Description,
    DateTime CreatedAt);

public interface ICreateTypeHandler
{
    /// <summary>
    /// Creates a document type
    /// </summary>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<CreateTypeResponse>> HandleAsync(
        CreateTypeRequest request,
        CancellationToken ct);
}

public class CreateTypeHandler(
    IValidator<CreateTypeRequest> validator,
    AppDbContext dbContext) : ICreateTypeHandler
{
    public async Task<Result<CreateTypeResponse>> HandleAsync(
        CreateTypeRequest request,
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

        return documentType.ToResponse();
    }
}
