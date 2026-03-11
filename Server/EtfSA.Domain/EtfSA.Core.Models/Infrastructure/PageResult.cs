namespace EtfSA.Core.Models.Infrastructure;

using System;
using System.Collections.Generic;

/// <summary>
/// Represents a paged result set.
/// </summary>
/// <typeparam name="T">The type of items in the result.</typeparam>
public class PageResult<T>
{
  /// <summary>
  /// Gets or sets the items in this page.
  /// </summary>
  public IReadOnlyList<T> Items { get; set; } = [];

  /// <summary>
  /// Gets or sets the total count of items across all pages.
  /// </summary>
  public int TotalCount { get; set; }

  /// <summary>
  /// Gets or sets the current page number (1-based).
  /// </summary>
  public int PageNumber { get; set; }

  /// <summary>
  /// Gets or sets the page size.
  /// </summary>
  public int PageSize { get; set; }

  /// <summary>
  /// Gets the total number of pages.
  /// </summary>
  public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;

  /// <summary>
  /// Gets whether there is a previous page.
  /// </summary>
  public bool HasPreviousPage => PageNumber > 1;

  /// <summary>
  /// Gets whether there is a next page.
  /// </summary>
  public bool HasNextPage => PageNumber < TotalPages;

  /// <summary>
  /// Creates an empty paged result.
  /// </summary>
  public static PageResult<T> Empty() => new()
  {
    Items = [],
    TotalCount = 0,
    PageNumber = 1,
    PageSize = 20
  };

  /// <summary>
  /// Creates a paged result from items.
  /// </summary>
  public static PageResult<T> Create(IReadOnlyList<T> items, int totalCount, int pageNumber, int pageSize)
  {
    return new PageResult<T>
    {
      Items = items,
      TotalCount = totalCount,
      PageNumber = pageNumber,
      PageSize = pageSize
    };
  }
}
