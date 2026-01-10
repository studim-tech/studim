using System.Linq.Expressions;

namespace Studim.Api.Common.Searching;

/// <summary>
/// Base class for configuring search fields on an entity.
/// Allows defining which fields should be searched when a search term is provided.
/// </summary>
public abstract class SearchConfiguration<TEntity>
{
    private readonly List<LambdaExpression> _searchExpressions = new();

    protected SearchConfiguration() => Configure();

    /// <summary>
    /// Override to configure searchable fields.
    /// </summary>
    protected abstract void Configure();

    /// <summary>
    /// Maps a field to be searchable using Contains logic.
    /// </summary>
    protected void MapSearchField(Expression<Func<TEntity, string>> fieldSelector)
        => _searchExpressions.Add(fieldSelector);

    /// <summary>
    /// Gets all configured search field expressions.
    /// </summary>
    internal IReadOnlyList<Expression<Func<TEntity, string>>> GetSearchExpressions()
        => _searchExpressions.Cast<Expression<Func<TEntity, string>>>().ToList();

    /// <summary>
    /// Checks if any search fields are configured.
    /// </summary>
    public bool HasSearchFields => _searchExpressions.Count > 0;

    /// <summary>
    /// Gets the count of searchable fields.
    /// </summary>
    public int SearchFieldCount => _searchExpressions.Count;
}

