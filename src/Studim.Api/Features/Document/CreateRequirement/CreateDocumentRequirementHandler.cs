using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.CreateRequirement;

public record CreateDocumentRequirementRequest(
    long DocumentTypeId,
    StudentStatus RequiredForStatus,
    bool IsMandatory,
    bool IsRequiredPhysicalCopy,
    DateOnly? DeadlineAt);

public record CreateDocumentRequirementResponse(
    long Id,
    long DocumentTypeId,
    StudentStatus RequiredForStatus,
    bool IsMandatory,
    bool IsRequiredPhysicalCopy,
    DateOnly? DeadlineAt,
    DateTime CreatedAt);

public interface ICreateDocumentRequirementHandler
{
    /// <summary>
    /// Creates a new document requirement.
    /// </summary>
    Task<Result<CreateDocumentRequirementResponse>> HandleAsync(
        CreateDocumentRequirementRequest request,
        CancellationToken ct);
}

public class CreateDocumentRequirementHandler(
    IValidator<CreateDocumentRequirementRequest> validator,
    AppDbContext dbContext) : ICreateDocumentRequirementHandler
{
    public async Task<Result<CreateDocumentRequirementResponse>> HandleAsync(
        CreateDocumentRequirementRequest request,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var typeExists = await dbContext.DocumentTypes
            .AnyAsync(t => t.Id == request.DocumentTypeId, ct);

        if (!typeExists)
            return DocumentErrors.DocumentTypeNotFound(request.DocumentTypeId);

        var requirement = DocumentRequirement.Create(
            requiredForStatus: request.RequiredForStatus,
            documentTypeId: request.DocumentTypeId,
            isMandatory: request.IsMandatory,
            isRequiredPhysicalCopy: request.IsRequiredPhysicalCopy,
            deadline: request.DeadlineAt);

        dbContext.DocumentRequirements.Add(requirement);
        await dbContext.SaveChangesAsync(ct);

        return requirement.ToCreateDocumentRequirementResponse();
    }
}
