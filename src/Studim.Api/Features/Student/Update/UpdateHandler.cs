using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Features.Curator;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Update;

public interface IUpdateHandler
{
    /// <summary>
    /// Handles the update of a student's information.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    Task<Result<StudentResponse>> HandleAsync(
        long id,
        StudentUpdateRequest request,
        CancellationToken ct);
}

public class UpdateHandler(
    IValidator<StudentUpdateRequest> validator,
    AppDbContext dbContext) : IUpdateHandler
{
    public async Task<Result<StudentResponse>> HandleAsync(
        long id, StudentUpdateRequest request, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
            return validationResult.ToError();

        var student = await dbContext.Students
            .FirstOrDefaultAsync(s => s.Id == id, ct);
        if (student is null)
            return StudentErrors.NotFound();

        if (request.CuratorId.HasValue)
        {
            var curatorExists = await dbContext.Curators
                .AnyAsync(c => c.Id == request.CuratorId.Value, ct);
            if (!curatorExists)
                return CuratorErrors.NotFound(request.CuratorId.Value);
        }
        
        student.Update(
            firstName: request.FirstName, 
            lastName: request.LastName,
            dateOfBirth: request.DateOfBirth,
            phoneNumber: request.PhoneNumber,
            curatorId: request.CuratorId
        );
        await dbContext.SaveChangesAsync(ct);
        return student.ToResponse();
    }
}
