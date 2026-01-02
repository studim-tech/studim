using System.Linq.Expressions;
using Studim.Api.Common.Pagination;

namespace Studim.Api.Common.Sorting;

public abstract class SortConfiguration<TEntity>
{
    private readonly Dictionary<string, LambdaExpression> _sortMappings = new(StringComparer.OrdinalIgnoreCase);
    private string? _defaultSortField;
    private SortDirection _defaultDirection = SortDirection.Asc;

    protected SortConfiguration() => Configure();

    /// <summary>
    /// Override to configure sort mappings.
    /// </summary>
    protected abstract void Configure();

    /// <summary>
    /// Maps a sort field name to an entity property.
    /// </summary>
    protected void MapSort<TKey>(string fieldName, Expression<Func<TEntity, TKey>> keySelector)
        => _sortMappings[fieldName] = keySelector;

    /// <summary>
    /// Sets the default sort field and direction.
    /// </summary>
    protected void SetDefaultSort(string fieldName, SortDirection direction = SortDirection.Asc)
    {
        _defaultSortField = fieldName;
        _defaultDirection = direction;
    }

    /// <summary>
    /// Gets the expression for a sort field.
    /// </summary>
    internal LambdaExpression? GetSortExpression(string fieldName) 
        => _sortMappings.GetValueOrDefault(fieldName);

    /// <summary>
    /// Gets all allowed sort field names.
    /// </summary>
    public IReadOnlySet<string> AllowedFields => _sortMappings.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gets the default sort field.
    /// </summary>
    public string? DefaultSortField => _defaultSortField;

    /// <summary>
    /// Gets the default sort direction.
    /// </summary>
    public SortDirection DefaultDirection => _defaultDirection;

    /// <summary>
    /// Checks if a field is sortable.
    /// </summary>
    public bool IsSortable(string fieldName) => _sortMappings.ContainsKey(fieldName);
}
