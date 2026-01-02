using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.UpdateRequirement;

#region DTOs

public record UpdateDocumentRequirementRequest(
    long DocumentTypeId,
    StudentStatus RequiredForStatus,
    bool IsMandatory,
    bool IsRequiredPhysicalCopy,
    DateOnly? DeadlineAt);

public record UpdateDocumentRequirementResponse(
    long Id,
    long DocumentTypeId,
    StudentStatus RequiredForStatus,
    bool IsMandatory,
    bool IsRequiredPhysicalCopy,
    DateOnly? DeadlineAt,
    DateTime? UpdatedAt);

#endregion

public interface IUpdateDocumentRequirementHandler
{
    /// <summary>
    /// Updates an existing document requirement.
    /// </summary>
    Task<Result<UpdateDocumentRequirementResponse>> HandleAsync(
        long requirementId,
        UpdateDocumentRequirementRequest request,
        CancellationToken ct);
}

public class UpdateDocumentRequirementHandler(
    IValidator<UpdateDocumentRequirementRequest> validator,
    AppDbContext dbContext) : IUpdateDocumentRequirementHandler
{
    public async Task<Result<UpdateDocumentRequirementResponse>> HandleAsync(
        long requirementId,
        UpdateDocumentRequirementRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var requirement = await dbContext.DocumentRequirements
            .FirstOrDefaultAsync(r => r.Id == requirementId, ct);

        if (requirement is null)
            return DocumentErrors.RequirementNotFound(requirementId);

        var typeExists = await dbContext.DocumentTypes
            .AnyAsync(t => t.Id == request.DocumentTypeId, ct);

        if (!typeExists)
            return DocumentErrors.DocumentTypeNotFound(request.DocumentTypeId);

        requirement.Update(
            requiredForStatus: request.RequiredForStatus,
            documentTypeId: request.DocumentTypeId,
            isMandatory: request.IsMandatory,
            isRequiredPhysicalCopy: request.IsRequiredPhysicalCopy,
            deadline: request.DeadlineAt);

        await dbContext.SaveChangesAsync(ct);

        return requirement.ToUpdateDocumentRequirementResponse();
    }
}
