using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Result;
using Studim.Api.Features.Auth;
using Studim.Api.Features.Student;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Me.Types.GetById;

public interface IGetByIdTypeMeHandler
{
    /// <summary>
    /// Gets a document type by ID with the current student's document (if exists).
    /// </summary>
    Task<Result<DocumentTypeForStudentResponse>> HandleAsync(
        ClaimsPrincipal claims, long typeId, CancellationToken ct);
}

public sealed class GetByIdTypeMeHandler(AppDbContext dbContext) : IGetByIdTypeMeHandler
{
    public async Task<Result<DocumentTypeForStudentResponse>> HandleAsync(
        ClaimsPrincipal claims, long typeId, CancellationToken ct)
    {
        var userId = claims.TryGetUserId();
        if (userId is null)
            return AuthErrors.UserNotAuthorized();
        
        var student = await dbContext.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == userId, ct);
        
        if (student is null)
            return StudentErrors.NotFound();
        
        var documentType = await dbContext.DocumentTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == typeId, ct);
        
        if (documentType is null)
            return DocumentErrors.TypeNotFound(typeId);
        
        var studentDocument = await dbContext.Documents
            .AsNoTracking()
                .Include(d => d.Files)
            .AsSplitQuery()
            .FirstOrDefaultAsync(d => d.StudentId == student.Id && d.TypeId == typeId, ct);
        
        return documentType.ToForStudentResponse(studentDocument);
    }
}
