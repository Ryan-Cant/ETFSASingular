namespace EtfSA.Trades.App;

/// <summary>
/// Role definitions for the Trades bounded context.
/// </summary>
public static class TradesRoles
{
  /// <summary>
  /// Trade batch entity roles.
  /// </summary>
  public static class TradeBatches
  {
    /// <summary>
    /// Role required to view trade batches.
    /// </summary>
    public const string View = "TradeBatches.View";

    /// <summary>
    /// Role required to edit trade batches.
    /// </summary>
    public const string Edit = "TradeBatches.Edit";

    /// <summary>
    /// Role required to delete trade batches.
    /// </summary>
    public const string Delete = "TradeBatches.Delete";
  }

  /// <summary>
  /// Trade request entity roles.
  /// </summary>
  public static class TradeRequests
  {
    /// <summary>
    /// Role required to view trade requests.
    /// </summary>
    public const string View = "TradeRequests.View";

    /// <summary>
    /// Role required to edit trade requests.
    /// </summary>
    public const string Edit = "TradeRequests.Edit";

    /// <summary>
    /// Role required to delete trade requests.
    /// </summary>
    public const string Delete = "TradeRequests.Delete";
  }

  /// <summary>
  /// Recurring trade request entity roles.
  /// </summary>
  public static class RecurringTradeRequests
  {
    /// <summary>
    /// Role required to view recurring trade requests.
    /// </summary>
    public const string View = "RecurringTradeRequests.View";

    /// <summary>
    /// Role required to edit recurring trade requests.
    /// </summary>
    public const string Edit = "RecurringTradeRequests.Edit";

    /// <summary>
    /// Role required to delete recurring trade requests.
    /// </summary>
    public const string Delete = "RecurringTradeRequests.Delete";
  }

  /// <summary>
  /// Cart entity roles.
  /// </summary>
  public static class Carts
  {
    /// <summary>
    /// Role required to view carts.
    /// </summary>
    public const string View = "Carts.View";

    /// <summary>
    /// Role required to edit carts.
    /// </summary>
    public const string Edit = "Carts.Edit";

    /// <summary>
    /// Role required to delete carts.
    /// </summary>
    public const string Delete = "Carts.Delete";
  }
}
