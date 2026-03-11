namespace EtfSA.Core.Models.Infrastructure;

/// <summary>
/// Represents a paged request with optional criteria.
/// </summary>
/// <typeparam name="TCriteria">The type of criteria for filtering.</typeparam>
public class PageRequest<TCriteria> where TCriteria : class, new()
{
  /// <summary>
  /// Gets or sets the page number (1-based).
  /// </summary>
  public int PageNumber { get; set; } = 1;

  /// <summary>
  /// Gets or sets the number of items per page.
  /// </summary>
  public int PageSize { get; set; } = 20;

  /// <summary>
  /// Gets or sets the sort column name.
  /// </summary>
  public string? SortColumn { get; set; }

  /// <summary>
  /// Gets or sets whether to sort in descending order.
  /// </summary>
  public bool SortDescending { get; set; }

  /// <summary>
  /// Gets or sets the criteria for filtering.
  /// </summary>
  public TCriteria Criteria { get; set; } = new();

  /// <summary>
  /// Gets the number of items to skip.
  /// </summary>
  public int Skip => (PageNumber - 1) * PageSize;
}

/// <summary>
/// Represents a paged request without criteria.
/// </summary>
public class PageRequest : PageRequest<EmptyCriteria>
{
}

/// <summary>
/// Empty criteria class for requests without filtering.
/// </summary>
public class EmptyCriteria
{
}
