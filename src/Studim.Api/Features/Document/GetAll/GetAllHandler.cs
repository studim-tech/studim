using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Domain;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.GetAll;

public record GetAllDocumentsResponse(
    long Id,
    long StudentId,
    string? StudentFirstName,
    string? StudentLastName,
    long TypeId,
    string? TypeName,
    string? TypeCode,
    string FileName,
    string ContentType,
    long SizeInBytes,
    DocumentState State,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? StateChangedAt);

public interface IGetAllHandler
{
    /// <summary>
    /// Retrieves all documents with pagination and filtering.
    /// </summary>
    Task<Result<PaginatedResponse<GetAllDocumentsResponse>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct);
}

public class GetAllHandler(AppDbContext dbContext) : IGetAllHandler
{
    private static readonly DocumentSortConfiguration SortConfig = new();
    private static readonly DocumentFilterConfiguration FilterConfig = new();
    
    public async Task<Result<PaginatedResponse<GetAllDocumentsResponse>>> HandleAsync(
        PaginationRequest pagination, string? filter, CancellationToken ct)
        => await dbContext.Documents
            .AsNoTracking()
            .Include(d => d.Student)
            .Include(d => d.Type)
            .ToPaginatedAsync(
                pagination,
                SortConfig,
                FilterConfig,
                filter, 
                d => d.ToResponse(), 
                ct);
}
