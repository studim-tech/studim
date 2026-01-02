using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.GetRequirement;

public record GetMinimalDocumentTypeResponse(
    long Id,
    string Name,
    string Code,
    string? Description);

public record GetDocumentRequirementResponse(
    long Id,
    GetMinimalDocumentTypeResponse? DocumentType,
    bool IsMandatory,
    bool IsRequiredPhysicalCopy,
    DateOnly? DeadlineAt,
    StudentStatus RequiredForStatus);

public interface IGetRequirementsHandler
{
    /// <summary>
    /// Retrieves a document requirement by its ID.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<GetDocumentRequirementResponse>> GetByIdAsync(
        long id, CancellationToken ct);
}

public class GetRequirementsHandler(AppDbContext dbContext) : IGetRequirementsHandler
{
    public async Task<Result<GetDocumentRequirementResponse>> GetByIdAsync(
        long id, CancellationToken ct)
    {
        var requirement = await dbContext.DocumentRequirements
            .AsNoTracking()
            .Include(r => r.DocumentType)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

        if (requirement is null)
            return DocumentErrors.RequirementNotFound(id);

        return requirement.ToResponse();
    }
}