namespace EtfSA.Core.Models.Infrastructure;

using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Extension methods for IQueryable.
/// </summary>
public static class QueryableExtensions
{
  /// <summary>
  /// Converts an IQueryable to a paged result.
  /// </summary>
  /// <typeparam name="T">The type of items.</typeparam>
  /// <param name="query">The query to paginate.</param>
  /// <param name="pageRequest">The page request.</param>
  /// <param name="cancellationToken">The cancellation token.</param>
  /// <returns>A paged result.</returns>
  public static async Task<PageResult<T>> ToPageAsync<T>(
    this IQueryable<T> query,
    PageRequest pageRequest,
    CancellationToken cancellationToken = default)
  {
    var totalCount = await query.CountAsync(cancellationToken).ConfigureAwait(false);

    var items = await query
      .Skip(pageRequest.Skip)
      .Take(pageRequest.PageSize)
      .ToListAsync(cancellationToken)
      .ConfigureAwait(false);

    return PageResult<T>.Create(items, totalCount, pageRequest.PageNumber, pageRequest.PageSize);
  }

  /// <summary>
  /// Converts an IQueryable to a paged result with criteria.
  /// </summary>
  /// <typeparam name="T">The type of items.</typeparam>
  /// <typeparam name="TCriteria">The type of criteria.</typeparam>
  /// <param name="query">The query to paginate.</param>
  /// <param name="pageRequest">The page request with criteria.</param>
  /// <param name="cancellationToken">The cancellation token.</param>
  /// <returns>A paged result.</returns>
  public static async Task<PageResult<T>> ToPageAsync<T, TCriteria>(
    this IQueryable<T> query,
    PageRequest<TCriteria> pageRequest,
    CancellationToken cancellationToken = default)
    where TCriteria : class, new()
  {
    var totalCount = await query.CountAsync(cancellationToken).ConfigureAwait(false);

    var items = await query
      .Skip(pageRequest.Skip)
      .Take(pageRequest.PageSize)
      .ToListAsync(cancellationToken)
      .ConfigureAwait(false);

    return PageResult<T>.Create(items, totalCount, pageRequest.PageNumber, pageRequest.PageSize);
  }

  /// <summary>
  /// Applies sorting to the query based on a column name.
  /// </summary>
  /// <typeparam name="T">The type of items.</typeparam>
  /// <param name="query">The query to sort.</param>
  /// <param name="sortColumn">The column name to sort by.</param>
  /// <param name="descending">Whether to sort in descending order.</param>
  /// <returns>The sorted query.</returns>
  public static IQueryable<T> ApplySort<T>(
    this IQueryable<T> query,
    string? sortColumn,
    bool descending = false)
  {
    if (string.IsNullOrWhiteSpace(sortColumn))
      return query;

    if (typeof(T).GetProperty(sortColumn, BindingFlags.Public | BindingFlags.Instance) == null)
      return query;

    var parameter = Expression.Parameter(typeof(T), "x");
    var property = Expression.Property(parameter, sortColumn);
    var lambda = Expression.Lambda(property, parameter);

    var methodName = descending ? "OrderByDescending" : "OrderBy";
    var resultExpression = Expression.Call(
      typeof(Queryable),
      methodName,
      [typeof(T), property.Type],
      query.Expression,
      Expression.Quote(lambda));

    return query.Provider.CreateQuery<T>(resultExpression);
  }
}
