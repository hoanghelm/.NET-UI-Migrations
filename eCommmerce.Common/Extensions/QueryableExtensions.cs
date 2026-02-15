using System.Linq.Expressions;

namespace eCommmerce.Common.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<T> WhereIf<T>(this IQueryable<T> query, bool condition, Expression<Func<T, bool>> predicate)
        => condition ? query.Where(predicate) : query;

    public static IQueryable<T> PageBy<T>(this IQueryable<T> query, int pageNumber, int pageSize)
        => query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
}
