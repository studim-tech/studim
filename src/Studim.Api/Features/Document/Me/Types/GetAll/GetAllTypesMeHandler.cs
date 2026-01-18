using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Me.Types.GetAll;

public interface IGetAllTypesMeHandler
{
    /// <summary>
    /// Gets all document types with the current student's document (if exists).
    /// </summary>
    Task<Result<IReadOnlyList<DocumentTypeForStudentResponse>>> HandleAsync(
        ClaimsPrincipal claims, CancellationToken ct);
}

public sealed class GetAllTypesMeHandler(AppDbContext dbContext) : IGetAllTypesMeHandler
{
    public async Task<Result<IReadOnlyList<DocumentTypeForStudentResponse>>> HandleAsync(
        ClaimsPrincipal claims, CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotAuthorized();
        
        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
        if (student is null)
            return StudentErrors.NotFound();
        
        var documentTypes = await dbContext.DocumentTypes
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .ToListAsync(ct);
        
        var studentDocuments = await dbContext.Documents
            .AsNoTracking()
                .Include(d => d.Files)
            .AsSplitQuery()
            .Where(d => d.StudentId == student.Id)
            .ToDictionaryAsync(d => d.TypeId, ct);
        
        var result = documentTypes
            .Select(type => type.ToForStudentResponse(
                studentDocuments.GetValueOrDefault(type.Id)))
            .ToList();
        return result;
    }
}
