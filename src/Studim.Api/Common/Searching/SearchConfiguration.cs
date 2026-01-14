using System.Linq.Expressions;

namespace Studim.Api.Common.Searching;

/// <summary>
/// Internal mapping data for a search field.
/// </summary>
internal class SearchFieldMapping
{
    public string FieldName { get; }
    public LambdaExpression PropertySelector { get; }

    public SearchFieldMapping(string fieldName, LambdaExpression propertySelector)
    {
        FieldName = fieldName;
        PropertySelector = propertySelector;
    }
}

/// <summary>
/// Base class for configuring search fields on an entity.
/// Allows defining which fields should be searched when a search term is provided.
/// </summary>
public abstract class SearchConfiguration<TEntity>
{
    private readonly Dictionary<string, SearchFieldMapping> _searchMappings = new(StringComparer.OrdinalIgnoreCase);

    protected SearchConfiguration() => Configure();

    /// <summary>
    /// Override to configure searchable fields.
    /// </summary>
    protected abstract void Configure();

    /// <summary>
    /// Maps a field to be searchable using Contains logic.
    /// </summary>
    protected void MapSearchField<TProperty>(
        string fieldName,
        Expression<Func<TEntity, TProperty>> propertySelector)
    {
        var mapping = new SearchFieldMapping(fieldName, propertySelector);
        _searchMappings[fieldName] = mapping;
    }

    /// <summary>
    /// Gets the mapping for a search field.
    /// </summary>
    internal SearchFieldMapping? GetMapping(string fieldName)
        => _searchMappings.GetValueOrDefault(fieldName);

    /// <summary>
    /// Gets all allowed search field names.
    /// </summary>
    public IReadOnlySet<string> AllowedFields => _searchMappings.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Checks if any search fields are configured.
    /// </summary>
    public bool HasSearchFields => _searchMappings.Count > 0;

    /// <summary>
    /// Gets the count of searchable fields.
    /// </summary>
    public int SearchFieldCount => _searchMappings.Count;

    /// <summary>
    /// Gets all configured search field names.
    /// </summary>
    internal IReadOnlyList<SearchFieldMapping> GetAllMappings()
        => _searchMappings.Values.ToList();
}

