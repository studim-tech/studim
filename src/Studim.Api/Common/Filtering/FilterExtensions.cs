using System.ComponentModel;
using System.Linq.Expressions;

namespace Studim.Api.Common.Filtering;

/// <summary>
/// Extension methods for applying filters to IQueryable.
/// </summary>
public static class FilterExtensions
{
    /// <summary>
    /// Applies filter items to a queryable.
    /// </summary>
    public static IQueryable<TEntity> ApplyFilters<TEntity>(
        this IQueryable<TEntity> query,
        IReadOnlyList<FilterItem> filterItems,
        FilterConfiguration<TEntity> config)
    {
        foreach (var item in filterItems)
        {
            var mapping = config.GetMapping(item.Field);
            if (mapping is null)
                continue;

            var predicate = BuildPredicate<TEntity>(mapping.PropertySelector, item.Operator, item.Value, mapping.PropertyType);
            if (predicate is not null)
                query = query.Where(predicate);
        }

        return query;
    }

    /// <summary>
    /// Parses filter string and applies filters to queryable.
    /// </summary>
    public static IQueryable<TEntity> ApplyFilters<TEntity>(
        this IQueryable<TEntity> query,
        string? filterString,
        FilterConfiguration<TEntity> config)
    {
        var items = FilterParser.Parse(filterString, config);
        return query.ApplyFilters(items, config);
    }

    private static Expression<Func<TEntity, bool>>? BuildPredicate<TEntity>(
        LambdaExpression propertySelector,
        FilterOperator op,
        string value,
        Type propertyType)
    {
        var parameter = propertySelector.Parameters[0];
        var property = propertySelector.Body;

        var convertedValue = ConvertValue(value, propertyType);
        if (convertedValue is null && op != FilterOperator.Equal && op != FilterOperator.NotEqual)
            return null;

        var comparison = op switch
        {
            FilterOperator.Equal => BuildEqualExpression(property, convertedValue, propertyType),
            FilterOperator.NotEqual => Expression.Not(BuildEqualExpression(property, convertedValue, propertyType)),
            FilterOperator.GreaterThan => Expression.GreaterThan(property, Expression.Constant(convertedValue, propertyType)),
            FilterOperator.GreaterThanOrEqual => Expression.GreaterThanOrEqual(property, Expression.Constant(convertedValue, propertyType)),
            FilterOperator.LessThan => Expression.LessThan(property, Expression.Constant(convertedValue, propertyType)),
            FilterOperator.LessThanOrEqual => Expression.LessThanOrEqual(property, Expression.Constant(convertedValue, propertyType)),
            FilterOperator.Contains => BuildStringMethodCall(property, "Contains", value),
            FilterOperator.StartsWith => BuildStringMethodCall(property, "StartsWith", value),
            FilterOperator.EndsWith => BuildStringMethodCall(property, "EndsWith", value),
            FilterOperator.In => BuildInExpression(property, value, propertyType),
            _ => null
        };

        if (comparison is null)
            return null;

        return Expression.Lambda<Func<TEntity, bool>>(comparison, parameter);
    }

    private static Expression BuildEqualExpression(Expression property, object? value, Type propertyType)
    {
        if (value is null)
        {
            if (Nullable.GetUnderlyingType(propertyType) is not null || !propertyType.IsValueType)
                return Expression.Equal(property, Expression.Constant(null, propertyType));
        }

        return Expression.Equal(property, Expression.Constant(value, propertyType));
    }

    private static Expression? BuildStringMethodCall(Expression property, string methodName, string value)
    {
        if (property.Type != typeof(string))
            return null;

        var method = typeof(string).GetMethod(methodName, [typeof(string)]);
        if (method is null)
            return null;

        // Handle null strings - return false if property is null
        var nullCheck = Expression.NotEqual(property, Expression.Constant(null, typeof(string)));
        var methodCall = Expression.Call(property, method, Expression.Constant(value));
        
        return Expression.AndAlso(nullCheck, methodCall);
    }

    private static Expression? BuildInExpression(Expression property, string value, Type propertyType)
    {
        var values = value.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (values.Length == 0)
            return null;

        var convertedValues = values
            .Select(v => ConvertValue(v, propertyType))
            .Where(v => v is not null)
            .ToList();

        if (convertedValues.Count == 0)
            return null;

        Expression? result = null;
        foreach (var convertedValue in convertedValues)
        {
            var equalExpr = Expression.Equal(property, Expression.Constant(convertedValue, propertyType));
            result = result is null ? equalExpr : Expression.OrElse(result, equalExpr);
        }

        return result;
    }

    private static object? ConvertValue(string value, Type targetType)
    {
        try
        {
            var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            if (string.IsNullOrEmpty(value))
                return Nullable.GetUnderlyingType(targetType) is not null ? null : default;

            if (underlyingType.IsEnum)
            {
                if (Enum.TryParse(underlyingType, value, ignoreCase: true, out var enumValue))
                    return enumValue;
                if (int.TryParse(value, out var intValue))
                    return Enum.ToObject(underlyingType, intValue);
                return null;
            }

            var converter = TypeDescriptor.GetConverter(underlyingType);
            if (converter.CanConvertFrom(typeof(string)))
                return converter.ConvertFromInvariantString(value);

            return Convert.ChangeType(value, underlyingType);
        }
        catch
        {
            return null;
        }
    }
}
