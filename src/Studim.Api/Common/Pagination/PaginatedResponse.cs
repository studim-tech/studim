namespace Studim.Api.Common.Pagination;

/// <summary>
/// Represents a paginated response with items and pagination metadata.s
/// </summary>
/// <param name="Items"></param>
/// <param name="Pagination"></param>
/// <typeparam name="T"></typeparam>
public record PaginatedResponse<T>(
    IReadOnlyList<T> Items,
    PaginationMeta Pagination);

/// <summary>
/// Specifies the direction of sorting.
/// </summary>
public enum SortDirection
{
    Asc,
    Desc
}

public record PaginationMeta(
    int Total,
    int Page,
    int Limit,
    int TotalPages,
    IReadOnlyDictionary<string, SortDirection>? OrderBy = null)
{
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;

    public static PaginationMeta Create(
        int total, 
        PaginationRequest request, 
        IReadOnlyDictionary<string, SortDirection>? orderBy = null)
    {
        var limit = request.GetLimit();
        var totalPages = total == 0 ? 1 : (int)Math.Ceiling(total / (double)limit);
        
        return new PaginationMeta(
            total,
            request.GetPage(),
            limit,
            totalPages,
            orderBy);
    }
}
