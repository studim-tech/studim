using Studim.Api.Common.Pagination;

namespace Studim.Api.Common.Sorting;

/// <summary>
/// Represents a parsed sort item with field name and direction.
/// </summary>
public record SortItem(string Field, SortDirection Direction)
{
    public bool IsDescending => Direction == SortDirection.Desc;
}

public static class SortParser
{
    public static IReadOnlyList<SortItem> Parse<TEntity>(
        string? orderBy, 
        SortConfiguration<TEntity> config)
    {
        if (string.IsNullOrWhiteSpace(orderBy))
        {
            return config.DefaultSortField is not null
                ? [new SortItem(config.DefaultSortField, config.DefaultDirection)]
                : [];
        }
        var items = new List<SortItem>();
        var seenFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var parts = orderBy.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var part in parts)
        {
            var (field, direction) = ParseSortPart(part);
            if (!config.IsSortable(field) || !seenFields.Add(field))
                continue;

            items.Add(new SortItem(field, direction));
        }

        if (items.Count == 0 && config.DefaultSortField is not null)
        {
            items.Add(new SortItem(config.DefaultSortField, config.DefaultDirection));
        }

        return items;
    }

    private static (string Field, SortDirection Direction) ParseSortPart(string part)
    {
        var colonIndex = part.LastIndexOf(':');
        if (colonIndex <= 0)
            return (part.Trim(), SortDirection.Asc);

        var field = part[..colonIndex].Trim();
        var directionStr = part[(colonIndex + 1)..].Trim();
        
        var direction = directionStr.Equals("desc", StringComparison.OrdinalIgnoreCase)
            ? SortDirection.Desc
            : SortDirection.Asc;

        return (field, direction);
    }

    public static IReadOnlyDictionary<string, SortDirection> ToOrderByDictionary(IReadOnlyList<SortItem> items)
        => items.ToDictionary(x => x.Field, x => x.Direction);
}
