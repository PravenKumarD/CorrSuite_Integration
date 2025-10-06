using corr.integration.model.common;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;

namespace corr.integration.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<T> ApplySorting<T>(this IQueryable<T> query, List<SortCriteria>? sortCriteria) where T : class
    {
        if (sortCriteria != null && sortCriteria.Any())
        {
            // Initialize sorting with the first criteria
            var firstCriteria = sortCriteria.First();
            if (firstCriteria != null && firstCriteria.Column != null)
            {
                var sortExpression = firstCriteria.Column;
                query = firstCriteria.Order?.ToLower() == "desc"
                    ? query.OrderByDescending(q => EF.Property<object>(q, sortExpression))
                    : query.OrderBy(q => EF.Property<object>(q, sortExpression));
            }
        }
        return query;
    }
    private static IQueryable<T> ApplyOrder<T>(IQueryable<T> query, SortCriteria criteria, string internalObject, bool isFirst) where T : class
    {
        var parameter = Expression.Parameter(typeof(T), "x");
        Expression property = parameter;
 
        if (!string.IsNullOrEmpty(internalObject))
        {
            property = Expression.Property(property, internalObject);
        }
 
        property = Expression.Property(property, criteria.Column);
 
        var lambda = Expression.Lambda(property, parameter);
        var methodName = isFirst
            ? (criteria.Order?.ToLower() == "desc" ? "OrderByDescending" : "OrderBy")
            : (criteria.Order?.ToLower() == "desc" ? "ThenByDescending" : "ThenBy");
 
        var resultExpression = Expression.Call(typeof(Queryable), methodName, new Type[] { query.ElementType, property.Type },
            query.Expression, Expression.Quote(lambda));
 
        return query.Provider.CreateQuery<T>(resultExpression);
    }
    public static IQueryable<T> ApplySorting<T>(this IQueryable<T> query, List<SortCriteria>? sortCriteria, string internalObject ) where T : class
    {
        if (sortCriteria != null && sortCriteria.Any())
        {
            // Initialize sorting with the first criteria
            var firstCriteria = sortCriteria.First();
            if (firstCriteria != null && firstCriteria.Column != null)
            {
                query = ApplyOrder(query, firstCriteria, internalObject, true);
            }
 
            // Apply additional sorting criteria
            foreach (var criteria in sortCriteria.Skip(1))
            {
                if (criteria != null && criteria.Column != null)
                {
                    query = ApplyOrder(query, criteria, internalObject, false);
                }
            }
        }
        return query;
    }

    public static IQueryable<T> ApplyPagination<T>(this IQueryable<T> query, int pageSize, int pageNumber) where T : class
    {
        return query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
    }

    public static IQueryable<T> ApplySearchCriteria<T>(this IQueryable<T> query, List<SearchCriteria>? searchCriterias = null, string internalObject = null) where T : class
    {
        if (searchCriterias != null && searchCriterias.Any())
        {
            foreach (var criteria in searchCriterias)
            {
                if (!string.IsNullOrEmpty(criteria.Value1))
                {
                    query = ApplySearchCriterion(query, criteria, internalObject);
                }
            }
        }
        return query;
    }

    public static IQueryable<T> ApplySearchCriterion<T>(this IQueryable<T> query, SearchCriteria criteria, string internalObject = null) where T : class
    {
        var objectName = internalObject != null ? $"{internalObject}." : "";
        var column = $"{objectName}{criteria.Column}";
        if (criteria.Value1 == null)
        {
            return query;
        }
        var value = criteria.Value1?.ToString().ToLower();
        if (internalObject != null)
        {
            query = query.Include(c => EF.Property<object>(c, internalObject));
        }

        // Handling dynamic nested properties
        var parameter = Expression.Parameter(typeof(T), "c");
        var propertyExpression = GetPropertyExpression(parameter, column);

        // Determine if the property is numeric or string
        var propertyType = ((PropertyInfo)((MemberExpression)propertyExpression).Member).PropertyType;

        Expression comparisonExpression = null;
        switch (criteria.Op?.ToLower())
        {
            case SearchOperations.EQUAL:
                {
                    if (propertyType == typeof(string))
                    {
                        comparisonExpression = Expression.Equal(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), Expression.Constant(value, typeof(string)));
                    }
                    else if (IsNumericType(propertyType))
                    {
                        var numericValue = ConvertToNumeric(value, propertyType);
                        comparisonExpression = Expression.Equal(propertyExpression, Expression.Constant(numericValue, propertyType));
                    }
                    else if (IsBoolean(propertyType))
                    {
                        var booleanValue = Boolean.Parse(value);
                        comparisonExpression = Expression.Equal(propertyExpression, Expression.Constant(booleanValue, propertyType));
                    }
                    break;
                }
            case SearchOperations.NOT_EQUAL:
                {
                    if (propertyType == typeof(string))
                    {
                        comparisonExpression = Expression.NotEqual(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), Expression.Constant(value, typeof(string)));
                    }
                    else if (IsNumericType(propertyType))
                    {
                        var numericValue = ConvertToNumeric(value, propertyType);
                        comparisonExpression = Expression.NotEqual(propertyExpression, Expression.Constant(numericValue, propertyType));
                    }
                    else if (IsBoolean(propertyType))
                    {
                        var booleanValue = Boolean.Parse(value);
                        comparisonExpression = Expression.NotEqual(propertyExpression, Expression.Constant(booleanValue, propertyType));
                    }
                    break;
                }
            case SearchOperations.LESS_THAN:
                {
                    if (propertyType == typeof(string))
                    {
                        comparisonExpression = Expression.LessThan(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), Expression.Constant(value, typeof(string)));
                    }
                    else if (IsNumericType(propertyType))
                    {
                        var numericValue = ConvertToNumeric(value, propertyType);
                        comparisonExpression = Expression.LessThan(propertyExpression, Expression.Constant(numericValue, propertyType));
                    }
                    break;
                }
            case SearchOperations.LESS_THAN_EQUAL:
                {
                    if (propertyType == typeof(string))
                    {
                        comparisonExpression = Expression.LessThanOrEqual(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), Expression.Constant(value, typeof(string)));
                    }
                    else if (IsNumericType(propertyType))
                    {
                        var numericValue = ConvertToNumeric(value, propertyType);
                        comparisonExpression = Expression.LessThanOrEqual(propertyExpression, Expression.Constant(numericValue, propertyType));
                    }
                    break;
                }
            case SearchOperations.GREATER_THAN:
                {
                    if (propertyType == typeof(string))
                    {
                        comparisonExpression = Expression.GreaterThan(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), Expression.Constant(value, typeof(string)));
                    }
                    else if (IsNumericType(propertyType))
                    {
                        var numericValue = ConvertToNumeric(value, propertyType);
                        comparisonExpression = Expression.GreaterThan(propertyExpression, Expression.Constant(numericValue, propertyType));
                    }
                    break;
                }
            case SearchOperations.GREATER_THAN_EQUAL:
                {
                    if (propertyType == typeof(string))
                    {
                        comparisonExpression = Expression.GreaterThanOrEqual(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), Expression.Constant(value, typeof(string)));
                    }
                    else if (IsNumericType(propertyType))
                    {
                        var numericValue = ConvertToNumeric(value, propertyType);
                        comparisonExpression = Expression.GreaterThanOrEqual(propertyExpression, Expression.Constant(numericValue, propertyType));
                    }
                    break;
                }
            case SearchOperations.STARTS_WITH:
                {
                    comparisonExpression = Expression.Call(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), typeof(string).GetMethod("StartsWith", new[] { typeof(string) }), Expression.Constant(value, typeof(string)));
                    break;
                }
            case SearchOperations.ENDS_WITH:
                {
                    comparisonExpression = Expression.Call(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), typeof(string).GetMethod("EndsWith", new[] { typeof(string) }), Expression.Constant(value, typeof(string)));
                    break;
                }
            case SearchOperations.CONTAINS:
                var valueExpression = Expression.Constant(value, typeof(string));
                comparisonExpression = Expression.Call(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), typeof(string).GetMethod("Contains", new[] { typeof(string) }), Expression.Constant(value, typeof(string)));
                break;
            case SearchOperations.NOT_CONTAINS:
                comparisonExpression = Expression.Not(Expression.Call(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), typeof(string).GetMethod("Contains", new[] { typeof(string) }), Expression.Constant(value, typeof(string))));
                break;
            case SearchOperations.BETWEEN:
                if (criteria.Value2 != null)
                {
                    var value2 = criteria.Value2.ToString().ToLower();
                    var value2Expression = Expression.Constant(value2, typeof(string));
                    if (propertyType == typeof(string))
                    {
                        comparisonExpression = Expression.AndAlso(
                            Expression.GreaterThanOrEqual(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), Expression.Constant(value, typeof(string))),
                            Expression.LessThanOrEqual(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), value2Expression)
                        );
                    }
                    else if (IsNumericType(propertyType))
                    {
                        var numericValue = ConvertToNumeric(value, propertyType);
                        var numericValue2 = ConvertToNumeric(value2, propertyType);
                        comparisonExpression = Expression.AndAlso(
                            Expression.GreaterThanOrEqual(propertyExpression, Expression.Constant(numericValue, propertyType)),
                            Expression.LessThanOrEqual(propertyExpression, Expression.Constant(numericValue2, propertyType))
                        );
                    }
                }
                else {
                    return query;
                }
                break;
            case SearchOperations.NOT_BETWEEN:
                if (criteria.Value2 != null)
                {
                    var value2 = criteria.Value2.ToString().ToLower();
                    var value2Expression = Expression.Constant(value2, typeof(string));
                    if (propertyType == typeof(string))
                    {
                        comparisonExpression = Expression.OrElse(
                            Expression.LessThan(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), Expression.Constant(value, typeof(string))),
                            Expression.GreaterThan(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), value2Expression)
                        );
                    }
                    else if (IsNumericType(propertyType))
                    {
                        var numericValue = ConvertToNumeric(value, propertyType);
                        var numericValue2 = ConvertToNumeric(value2, propertyType);
                        comparisonExpression = Expression.OrElse(
                            Expression.LessThan(propertyExpression, Expression.Constant(numericValue, propertyType)),
                            Expression.GreaterThan(propertyExpression, Expression.Constant(numericValue2, propertyType))
                        );
                    }
                }
                else {
                    return query;
                }
                break;
            case SearchOperations.NOT_STARTS_WITH:
                comparisonExpression = Expression.Not(Expression.Call(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), typeof(string).GetMethod("StartsWith", new[] { typeof(string) }), Expression.Constant(value, typeof(string))));
                break;
            case SearchOperations.NOT_ENDS_WITH:
                comparisonExpression = Expression.Not(Expression.Call(Expression.Call(propertyExpression, typeof(string).GetMethod("ToLower", Type.EmptyTypes)), typeof(string).GetMethod("EndsWith", new[] { typeof(string) }), Expression.Constant(value, typeof(string))));
                break;
            default:
                return query;
        }
        var lambda = Expression.Lambda<Func<T, bool>>(comparisonExpression, parameter);
        return query.Where(lambda);
    }

    private static Expression GetPropertyExpression(Expression parameter, string column)
    {
        var properties = column.Split('.');
        Expression propertyExpression = parameter;

        foreach (var property in properties)
        {
            propertyExpression = Expression.Property(propertyExpression, property);
        }

        return propertyExpression;
    }

    private static bool IsNumericType(Type type)
    {
        return type == typeof(int) || type == typeof(long) || type == typeof(float) || type == typeof(double) || type == typeof(decimal)
               || type == typeof(Nullable<int>) || type == typeof(Nullable<long>) || type == typeof(Nullable<float>) || type == typeof(Nullable<double>) || type == typeof(Nullable<decimal>);
    }

    private static bool IsBoolean(Type type)
    {
        if (type == typeof(bool) || type == typeof(Boolean))
        {
            return true;
        }
        return false;
    }

    private static bool IsNullableBoolean(Type type)
    {
        return (type == typeof(Nullable<bool>)) || (type == typeof(Nullable<Boolean>));
    }

    private static object ConvertToNumeric(string value, Type type)
    {
        if (type == typeof(int)) return int.Parse(value);
        if (type == typeof(long)) return long.Parse(value);
        if (type == typeof(float)) return float.Parse(value);
        if (type == typeof(double)) return double.Parse(value);
        if (type == typeof(decimal)) return decimal.Parse(value);
        if(type == typeof(Nullable<int>)) return int.Parse(value);
        if (type == typeof(Nullable<long>)) return long.Parse(value);
        if (type == typeof(Nullable<float>)) return float.Parse(value);
        if (type == typeof(Nullable<double>)) return double.Parse(value);
        if (type == typeof(Nullable<decimal>)) return decimal.Parse(value);
        throw new ArgumentException("Unsupported numeric type");
    }
}