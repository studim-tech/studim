using System.Linq.Expressions;

namespace Studim.Api.Common.Searching;

/// <summary>
/// Extension methods for applying search to queryables.
/// </summary>
public static class SearchExtensions
{
    /// <summary>
    /// Applies search filtering to a queryable based on search configuration.
    /// </summary>
    public static IQueryable<TEntity> ApplySearch<TEntity>(
        this IQueryable<TEntity> query,
        string? searchTerm,
        SearchConfiguration<TEntity> searchConfig)
    {
        if (string.IsNullOrWhiteSpace(searchTerm) || !searchConfig.HasSearchFields)
            return query;

        var search = searchTerm.Trim();
        var searchExpressions = searchConfig.GetSearchExpressions();

        if (searchExpressions.Count == 0)
            return query;
        
        var parameter = Expression.Parameter(typeof(TEntity), "entity");
        Expression? combinedPredicate = null;

        foreach (var fieldExpression in searchExpressions)
        {
            var visitor = new ParameterReplacementVisitor(fieldExpression.Parameters[0], parameter);
            var body = visitor.Visit(fieldExpression.Body);
            
            var nullConstant = Expression.Constant(null, typeof(string));
            var notNullCheck = Expression.NotEqual(body, nullConstant);
            
            var containsMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;
            var searchConstant = Expression.Constant(search);
            var containsCall = Expression.Call(body, containsMethod, searchConstant);
            
            var safeContainsCheck = Expression.AndAlso(notNullCheck, containsCall);
            
            combinedPredicate = combinedPredicate == null
                ? safeContainsCheck
                : Expression.OrElse(combinedPredicate, safeContainsCheck);
        }

        if (combinedPredicate == null)
            return query;

        var lambda = Expression.Lambda<Func<TEntity, bool>>(combinedPredicate, parameter);
        return query.Where(lambda);
    }

    /// <summary>
    /// Helper class to replace expression parameters.
    /// </summary>
    private class ParameterReplacementVisitor : ExpressionVisitor
    {
        private readonly ParameterExpression _oldParameter;
        private readonly ParameterExpression _newParameter;

        public ParameterReplacementVisitor(ParameterExpression oldParameter, ParameterExpression newParameter)
        {
            _oldParameter = oldParameter;
            _newParameter = newParameter;
        }

        protected override Expression VisitParameter(ParameterExpression node)
            => node == _oldParameter ? _newParameter : base.VisitParameter(node);
    }
}

