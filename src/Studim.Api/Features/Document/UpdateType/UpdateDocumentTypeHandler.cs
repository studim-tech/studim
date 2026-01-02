using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.UpdateType;

#region DTOs

public record UpdateDocumentTypeRequest(
    string Name,
    string? Description);

public record UpdateDocumentTypeResponse(
    long Id,
    string Name,
    string Code,
    string? Description,
    DateTime? UpdatedAt);

#endregion

public interface IUpdateDocumentTypeHandler
{
    /// <summary>
    /// Updates an existing document type.
    /// </summary>
    Task<Result<UpdateDocumentTypeResponse>> HandleAsync(
        long typeId,
        UpdateDocumentTypeRequest request,
        CancellationToken ct);
}

public class UpdateDocumentTypeHandler(
    IValidator<UpdateDocumentTypeRequest> validator,
    AppDbContext dbContext) : IUpdateDocumentTypeHandler
{
    public async Task<Result<UpdateDocumentTypeResponse>> HandleAsync(
        long typeId,
        UpdateDocumentTypeRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var documentType = await dbContext.DocumentTypes
            .FirstOrDefaultAsync(t => t.Id == typeId, ct);

        if (documentType is null)
            return DocumentErrors.DocumentTypeNotFound(typeId);

        documentType.Update(
            name: request.Name,
            description: request.Description);

        await dbContext.SaveChangesAsync(ct);

        return documentType.ToUpdateDocumentTypeResponse();
    }
}
