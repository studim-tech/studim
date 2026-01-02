using System.Linq.Expressions;

namespace Studim.Api.Common.Filtering;

/// <summary>
/// Represents the comparison operator for a filter.
/// </summary>
public enum FilterOperator
{
    /// <summary>Exact match (==)</summary>
    Equal,
    /// <summary>Not equal (!=)</summary>
    NotEqual,
    /// <summary>Greater than (>)</summary>
    GreaterThan,
    /// <summary>Greater than or equal (>=)</summary>
    GreaterThanOrEqual,
    /// <summary>Less than (<)</summary>
    LessThan,
    /// <summary>Less than or equal (<=)</summary>
    LessThanOrEqual,
    /// <summary>String contains</summary>
    Contains,
    /// <summary>String starts with</summary>
    StartsWith,
    /// <summary>String ends with</summary>
    EndsWith,
    /// <summary>Value is in a collection</summary>
    In
}

/// <summary>
/// Metadata for a configured filter field.
/// </summary>
public record FilterFieldInfo(
    string FieldName,
    Type PropertyType,
    FilterOperator DefaultOperator,
    IReadOnlySet<FilterOperator> AllowedOperators);

/// <summary>
/// Base class for configuring filters on an entity.
/// </summary>
public abstract class FilterConfiguration<TEntity>
{
    private readonly Dictionary<string, FilterFieldMapping> _filterMappings = new(StringComparer.OrdinalIgnoreCase);

    protected FilterConfiguration() => Configure();

    /// <summary>
    /// Override to configure filter mappings.
    /// </summary>
    protected abstract void Configure();

    /// <summary>
    /// Maps a filter field name to an entity property with default Equal operator.
    /// </summary>
    protected FilterFieldBuilder<TEntity, TProperty> MapFilter<TProperty>(
        string fieldName,
        Expression<Func<TEntity, TProperty>> propertySelector)
    {
        var mapping = new FilterFieldMapping(fieldName, propertySelector, typeof(TProperty));
        _filterMappings[fieldName] = mapping;
        return new FilterFieldBuilder<TEntity, TProperty>(mapping);
    }

    /// <summary>
    /// Gets the mapping for a filter field.
    /// </summary>
    internal FilterFieldMapping? GetMapping(string fieldName)
        => _filterMappings.GetValueOrDefault(fieldName);

    /// <summary>
    /// Gets all allowed filter field names.
    /// </summary>
    public IReadOnlySet<string> AllowedFields => _filterMappings.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gets metadata for all configured filters.
    /// </summary>
    public IReadOnlyList<FilterFieldInfo> GetFieldsInfo()
        => _filterMappings.Values
            .Select(m => new FilterFieldInfo(m.FieldName, m.PropertyType, m.DefaultOperator, m.AllowedOperators))
            .ToList();

    /// <summary>
    /// Checks if a field is filterable.
    /// </summary>
    public bool IsFilterable(string fieldName) => _filterMappings.ContainsKey(fieldName);

    /// <summary>
    /// Checks if an operator is allowed for a field.
    /// </summary>
    public bool IsOperatorAllowed(string fieldName, FilterOperator op)
        => _filterMappings.TryGetValue(fieldName, out var mapping) && mapping.AllowedOperators.Contains(op);
}

/// <summary>
/// Internal mapping data for a filter field.
/// </summary>
internal class FilterFieldMapping
{
    public string FieldName { get; }
    public LambdaExpression PropertySelector { get; }
    public Type PropertyType { get; }
    public FilterOperator DefaultOperator { get; set; } = FilterOperator.Equal;
    public HashSet<FilterOperator> AllowedOperators { get; } = [FilterOperator.Equal];

    public FilterFieldMapping(string fieldName, LambdaExpression propertySelector, Type propertyType)
    {
        FieldName = fieldName;
        PropertySelector = propertySelector;
        PropertyType = propertyType;
    }
}

/// <summary>
/// Fluent builder for configuring a filter field.
/// </summary>
public class FilterFieldBuilder<TEntity, TProperty>
{
    private readonly FilterFieldMapping _mapping;

    internal FilterFieldBuilder(FilterFieldMapping mapping)
    {
        _mapping = mapping;
    }

    /// <summary>
    /// Sets the default operator for this filter field.
    /// </summary>
    public FilterFieldBuilder<TEntity, TProperty> WithDefaultOperator(FilterOperator op)
    {
        _mapping.DefaultOperator = op;
        _mapping.AllowedOperators.Add(op);
        return this;
    }

    /// <summary>
    /// Adds allowed operators for this filter field.
    /// </summary>
    public FilterFieldBuilder<TEntity, TProperty> AllowOperators(params FilterOperator[] operators)
    {
        foreach (var op in operators)
            _mapping.AllowedOperators.Add(op);
        return this;
    }

    /// <summary>
    /// Allows all comparison operators (Equal, NotEqual, GreaterThan, etc.)
    /// </summary>
    public FilterFieldBuilder<TEntity, TProperty> AllowComparisons()
    {
        _mapping.AllowedOperators.Add(FilterOperator.Equal);
        _mapping.AllowedOperators.Add(FilterOperator.NotEqual);
        _mapping.AllowedOperators.Add(FilterOperator.GreaterThan);
        _mapping.AllowedOperators.Add(FilterOperator.GreaterThanOrEqual);
        _mapping.AllowedOperators.Add(FilterOperator.LessThan);
        _mapping.AllowedOperators.Add(FilterOperator.LessThanOrEqual);
        return this;
    }

    /// <summary>
    /// Allows string operators (Contains, StartsWith, EndsWith).
    /// </summary>
    public FilterFieldBuilder<TEntity, TProperty> AllowStringOperators()
    {
        _mapping.AllowedOperators.Add(FilterOperator.Contains);
        _mapping.AllowedOperators.Add(FilterOperator.StartsWith);
        _mapping.AllowedOperators.Add(FilterOperator.EndsWith);
        return this;
    }
}
