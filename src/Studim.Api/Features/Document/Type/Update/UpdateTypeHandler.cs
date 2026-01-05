using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Features.Document.UpdateType;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Type.Update;

public record UpdateTypeRequest(
    string Name,
    string? Description);

public record UpdateTypeResponse(
    long Id,
    string Name,
    string Code,
    string? Description,
    DateTime? UpdatedAt);

public interface IUpdateTypeHandler
{
    /// <summary>
    /// Updates an existing document type.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<UpdateTypeResponse>> HandleAsync(
        long id,
        UpdateTypeRequest request,
        CancellationToken ct);
}

public class UpdateTypeHandler(
    IValidator<UpdateTypeRequest> validator,
    AppDbContext dbContext) : IUpdateTypeHandler
{
    public async Task<Result<UpdateTypeResponse>> HandleAsync(
        long id,
        UpdateTypeRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var documentType = await dbContext.DocumentTypes
            .FirstOrDefaultAsync(t => t.Id == id, ct);
        if (documentType is null)
            return DocumentErrors.DocumentTypeNotFound(id);

        documentType.Update(
            name: request.Name,
            description: request.Description);
        await dbContext.SaveChangesAsync(ct);
        return documentType.ToResponse();
    }
}
