using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Studim.Api.Common.Filtering;
using Studim.Api.Common.Pagination;
using Studim.Api.Common.Searching;
using Studim.Api.Common.Sorting;

namespace Studim.Api.Common.Extensions;

public static class QueryableExtensions
{
    /// <summary>
    /// Applies pagination, sorting, and mapping to a queryable.
    /// </summary>
    public static async Task<PaginatedResponse<TResult>> ToPaginatedAsync<TEntity, TResult>(
        this IQueryable<TEntity> query,
        PaginationRequest request,
        SortConfiguration<TEntity> sortConfig,
        Func<TEntity, TResult> mapper,
        CancellationToken ct = default)
    {
        var sortItems = SortParser.Parse(request.OrderBy, sortConfig);
        query = query.ApplySorting(sortItems, sortConfig);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip(request.GetSkip())
            .Take(request.GetLimit())
            .ToListAsync(ct);

        var mappedItems = items.Select(mapper).ToList();
        var orderBy = sortItems.Count > 0 
            ? SortParser.ToOrderByDictionary(sortItems) 
            : null;
        var pagination = PaginationMeta.Create(total, request, orderBy);

        return new PaginatedResponse<TResult>(mappedItems, pagination);
    }

    /// <summary>
    /// Applies filtering, pagination, sorting, and mapping to a queryable.
    /// </summary>
    public static async Task<PaginatedResponse<TResult>> ToPaginatedAsync<TEntity, TResult>(
        this IQueryable<TEntity> query,
        PaginationRequest request,
        SortConfiguration<TEntity> sortConfig,
        FilterConfiguration<TEntity> filterConfig,
        string? filterString,
        Func<TEntity, TResult> mapper,
        CancellationToken ct = default)
    {
        // Apply filters first
        query = query.ApplyFilters(filterString, filterConfig);

        // Then apply sorting and pagination
        return await query.ToPaginatedAsync(request, sortConfig, mapper, ct);
    }

    /// <summary>
    /// Applies filtering, pagination, sorting, and mapping to a queryable using pre-parsed filter items.
    /// </summary>
    public static async Task<PaginatedResponse<TResult>> ToPaginatedAsync<TEntity, TResult>(
        this IQueryable<TEntity> query,
        PaginationRequest request,
        SortConfiguration<TEntity> sortConfig,
        FilterConfiguration<TEntity> filterConfig,
        IReadOnlyList<FilterItem> filterItems,
        Func<TEntity, TResult> mapper,
        CancellationToken ct = default)
    {
        // Apply filters first
        query = query.ApplyFilters(filterItems, filterConfig);

        // Then apply sorting and pagination
        return await query.ToPaginatedAsync(request, sortConfig, mapper, ct);
    }

    /// <summary>
    /// Applies search, filtering, pagination, sorting, and mapping to a queryable.
    /// </summary>
    public static async Task<PaginatedResponse<TResult>> ToPaginatedAsync<TEntity, TResult>(
        this IQueryable<TEntity> query,
        PaginationRequest request,
        SortConfiguration<TEntity> sortConfig,
        FilterConfiguration<TEntity> filterConfig,
        SearchConfiguration<TEntity> searchConfig,
        string? filterString,
        string? searchTerm,
        Func<TEntity, TResult> mapper,
        CancellationToken ct = default)
    {
        // Apply search first
        query = query.ApplySearch(searchTerm, searchConfig);

        // Then apply filters
        query = query.ApplyFilters(filterString, filterConfig);

        // Then apply sorting and pagination
        return await query.ToPaginatedAsync(request, sortConfig, mapper, ct);
    }

    public static IQueryable<TEntity> ApplySorting<TEntity>(
        this IQueryable<TEntity> query,
        IReadOnlyList<SortItem> sortItems,
        SortConfiguration<TEntity> sortConfig)
    {
        if (sortItems.Count == 0)
            return query;

        IOrderedQueryable<TEntity>? orderedQuery = null;

        foreach (var item in sortItems)
        {
            var expression = sortConfig.GetSortExpression(item.Field);
            if (expression is null) continue;

            orderedQuery = orderedQuery is null
                ? query.ApplyOrderBy(expression, item.IsDescending)
                : orderedQuery.ApplyThenBy(expression, item.IsDescending);
        }

        return orderedQuery ?? query;
    }

    private static IOrderedQueryable<TEntity> ApplyOrderBy<TEntity>(
        this IQueryable<TEntity> query,
        LambdaExpression keySelector,
        bool descending)
    {
        var methodName = descending ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy);
        return (IOrderedQueryable<TEntity>)ApplyOrderMethod(query, keySelector, methodName);
    }

    private static IOrderedQueryable<TEntity> ApplyThenBy<TEntity>(
        this IOrderedQueryable<TEntity> query,
        LambdaExpression keySelector,
        bool descending)
    {
        var methodName = descending ? nameof(Queryable.ThenByDescending) : nameof(Queryable.ThenBy);
        return (IOrderedQueryable<TEntity>)ApplyOrderMethod(query, keySelector, methodName);
    }

    private static IQueryable ApplyOrderMethod(
        IQueryable query,
        LambdaExpression keySelector,
        string methodName)
    {
        var entityType = query.ElementType;
        var keyType = keySelector.ReturnType;

        var method = typeof(Queryable)
            .GetMethods()
            .First(m => m.Name == methodName && m.GetParameters().Length == 2)
            .MakeGenericMethod(entityType, keyType);

        return (IQueryable)method.Invoke(null, [query, keySelector])!;
    }
}
