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

        var searchTerms = searchTerm.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (searchTerms.Length == 0)
            return query;

        var mappings = searchConfig.GetAllMappings();
        if (mappings.Count == 0)
            return query;

        var parameter = Expression.Parameter(typeof(TEntity), "entity");
        Expression? combinedPredicate = null;

        foreach (var term in searchTerms)
        {
            Expression? termPredicate = null;

            // can be optimized
            foreach (var mapping in mappings)
            {
                var fieldPredicate = BuildFieldPredicate(parameter, mapping.PropertySelector, term);
                
                termPredicate = termPredicate == null
                    ? fieldPredicate
                    : Expression.OrElse(termPredicate, fieldPredicate);
            }

            if (termPredicate != null)
            {
                combinedPredicate = combinedPredicate == null
                    ? termPredicate
                    : Expression.AndAlso(combinedPredicate, termPredicate);
            }
        }

        if (combinedPredicate == null)
            return query;

        var lambda = Expression.Lambda<Func<TEntity, bool>>(combinedPredicate, parameter);
        return query.Where(lambda);
    }

    /// <summary>
    /// Builds a predicate for searching a single field.
    /// </summary>
    private static Expression BuildFieldPredicate(
        ParameterExpression parameter,
        LambdaExpression fieldSelector,
        string searchTerm)
    {
        var visitor = new ParameterReplacementVisitor(fieldSelector.Parameters[0], parameter);
        var fieldBody = visitor.Visit(fieldSelector.Body);
        var searchTermLower = searchTerm.ToLower();

        if (fieldBody.Type == typeof(string))
        {
            var nullConstant = Expression.Constant(null, typeof(string));
            var notNullCheck = Expression.NotEqual(fieldBody, nullConstant);

            var toLowerMethod = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
            var fieldBodyLower = Expression.Call(fieldBody, toLowerMethod);

            var containsMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;
            var searchConstant = Expression.Constant(searchTermLower);
            var containsCall = Expression.Call(fieldBodyLower, containsMethod, searchConstant);

            return Expression.AndAlso(notNullCheck, containsCall);
        }

        var toStringMethod = fieldBody.Type.GetMethod(nameof(ToString), Type.EmptyTypes);
        if (toStringMethod is not null)
        {
            var toStringCall = Expression.Call(fieldBody, toStringMethod);
            var toLowerMethod = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
            var toStringLower = Expression.Call(toStringCall, toLowerMethod);
            var containsMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;
            var searchConstant = Expression.Constant(searchTermLower);
            return Expression.Call(toStringLower, containsMethod, searchConstant);
        }

        var nullCheckFallback = Expression.NotEqual(fieldBody, Expression.Constant(null));
        var toLowerMethodFallback = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
        var fieldBodyLowerFallback = Expression.Call(fieldBody, toLowerMethodFallback);
        var containsMethodFallback = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;
        var searchConstantFallback = Expression.Constant(searchTermLower);
        var containsCallFallback = Expression.Call(fieldBodyLowerFallback, containsMethodFallback, searchConstantFallback);
        return Expression.AndAlso(nullCheckFallback, containsCallFallback);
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

