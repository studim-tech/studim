namespace Studim.Api.Common.Filtering;

/// <summary>
/// Represents a parsed filter item.
/// </summary>
public record FilterItem(string Field, FilterOperator Operator, string Value);

/// <summary>
/// Parses filter strings into filter items.
/// </summary>
public static class FilterParser
{
    private static readonly Dictionary<string, FilterOperator> OperatorMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["eq"] = FilterOperator.Equal,
        ["neq"] = FilterOperator.NotEqual,
        ["gt"] = FilterOperator.GreaterThan,
        ["gte"] = FilterOperator.GreaterThanOrEqual,
        ["lt"] = FilterOperator.LessThan,
        ["lte"] = FilterOperator.LessThanOrEqual,
        ["contains"] = FilterOperator.Contains,
        ["startswith"] = FilterOperator.StartsWith,
        ["endswith"] = FilterOperator.EndsWith,
        ["in"] = FilterOperator.In
    };

    /// <summary>
    /// Parses a filter string into filter items.
    /// Format: "field:operator:value,field2:value2" (operator defaults to eq if omitted)
    /// Examples: 
    ///   - "status:active" (equals)
    ///   - "age:gt:18" (greater than)
    ///   - "name:contains:john"
    ///   - "status:in:active|pending|review"
    /// </summary>
    public static IReadOnlyList<FilterItem> Parse<TEntity>(
        string? filterString,
        FilterConfiguration<TEntity> config)
    {
        if (string.IsNullOrWhiteSpace(filterString))
            return [];

        var items = new List<FilterItem>();
        var seenFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var parts = filterString.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var part in parts)
        {
            var filterItem = ParseFilterPart(part, config);
            if (filterItem is null || !seenFields.Add(filterItem.Field))
                continue;

            items.Add(filterItem);
        }

        return items;
    }

    /// <summary>
    /// Parses filter items from a dictionary (for query parameter binding).
    /// </summary>
    public static IReadOnlyList<FilterItem> ParseFromDictionary<TEntity>(
        IDictionary<string, string?> filters,
        FilterConfiguration<TEntity> config)
    {
        var items = new List<FilterItem>();

        foreach (var (key, value) in filters)
        {
            if (string.IsNullOrWhiteSpace(value))
                continue;

            var (field, op) = ParseFieldAndOperator(key);
            
            if (!config.IsFilterable(field))
                continue;

            var mapping = config.GetMapping(field);
            var effectiveOp = op ?? mapping!.DefaultOperator;

            if (!config.IsOperatorAllowed(field, effectiveOp))
                continue;

            items.Add(new FilterItem(field, effectiveOp, value));
        }

        return items;
    }

    private static FilterItem? ParseFilterPart<TEntity>(string part, FilterConfiguration<TEntity> config)
    {
        var segments = part.Split(':', 3);
        if (segments.Length == 0)
            return null;

        var field = segments[0].Trim();
        if (!config.IsFilterable(field))
            return null;

        var mapping = config.GetMapping(field);
        if (mapping is null)
            return null;

        FilterOperator op;
        string value;

        if (segments.Length == 2)
        {
            // field:value - use default operator
            op = mapping.DefaultOperator;
            value = segments[1].Trim();
        }
        else if (segments.Length >= 3)
        {
            // field:operator:value
            if (!OperatorMap.TryGetValue(segments[1].Trim(), out op))
                op = mapping.DefaultOperator;

            value = segments[2].Trim();
        }
        else
        {
            return null;
        }

        if (!config.IsOperatorAllowed(field, op))
            return null;

        return new FilterItem(field, op, value);
    }

    private static (string Field, FilterOperator? Operator) ParseFieldAndOperator(string key)
    {
        // Support formats like "name_contains", "age_gt", etc.
        var lastUnderscore = key.LastIndexOf('_');
        if (lastUnderscore > 0)
        {
            var potentialOp = key[(lastUnderscore + 1)..];
            if (OperatorMap.TryGetValue(potentialOp, out var op))
                return (key[..lastUnderscore], op);
        }

        return (key, null);
    }

    /// <summary>
    /// Gets the string representation of an operator.
    /// </summary>
    public static string GetOperatorString(FilterOperator op) => op switch
    {
        FilterOperator.Equal => "eq",
        FilterOperator.NotEqual => "neq",
        FilterOperator.GreaterThan => "gt",
        FilterOperator.GreaterThanOrEqual => "gte",
        FilterOperator.LessThan => "lt",
        FilterOperator.LessThanOrEqual => "lte",
        FilterOperator.Contains => "contains",
        FilterOperator.StartsWith => "startswith",
        FilterOperator.EndsWith => "endswith",
        FilterOperator.In => "in",
        _ => "eq"
    };
}
