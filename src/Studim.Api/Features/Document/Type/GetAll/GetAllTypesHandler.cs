using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Extensions;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Result;
using Studim.Api.Infrastructure;

namespace Studim.Api.Features.Document.Type.GetAll;

public record GetTypeResponse(
    long Id,
    string Name,
    string Code,
    string? Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public interface IGetAllTypesHandler
{
    /// <summary>
    /// Retrieves all document types with pagination.
    /// </summary>
    Task<Result<PaginatedResponse<GetTypeResponse>>> HandleAsync(
        PaginationRequest request, string? filter, CancellationToken ct);
}

public sealed class GetAllTypesHandler(AppDbContext dbContext) : IGetAllTypesHandler
{
    private static readonly TypeSortConfiguration SortConfig = new();
    private static readonly TypeFilterConfiguration FilterConfig = new();
    public async Task<Result<PaginatedResponse<GetTypeResponse>>> HandleAsync(
        PaginationRequest request, string? filter, CancellationToken ct)
        => await dbContext.DocumentTypes
            .AsNoTracking()
            .ToPaginatedAsync(
                request, 
                    SortConfig, 
                    FilterConfig, 
                filter, 
                t => t.ToResponse(), ct);
}
