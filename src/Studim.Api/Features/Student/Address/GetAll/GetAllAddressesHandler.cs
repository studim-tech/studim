using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Student.Address.GetAll;

public record GetStudentAddressResponse(
    long Id,
    AddressType Type,
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);

public interface IGetAllAddressesHandler
{
    /// <summary>
    /// Gets all addresses for a specific student.
    /// </summary>
    Task<Result<IEnumerable<GetStudentAddressResponse>>> HandleAsync(
        long studentId,
        CancellationToken ct);
}

public class GetAllAddressesHandler(AppDbContext dbContext) : IGetAllAddressesHandler
{
    public async Task<Result<IEnumerable<GetStudentAddressResponse>>> HandleAsync(
        long studentId,
        CancellationToken ct)
    {
        var studentExists = await dbContext.Students
            .AnyAsync(s => s.Id == studentId, ct);
        if (!studentExists)
            return StudentErrors.NotFound();

        var addresses = await dbContext.Addresses
            .Where(a => a.StudentId == studentId)
            .Select(a => a.ToResponse())
            .ToListAsync(ct);

        return addresses;
    }
}
