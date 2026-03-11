namespace EtfSA.Investors.App;

using EtfSA.Core.Models.Infrastructure;

/// <summary>
/// Role definitions for the Investors bounded context.
/// </summary>
public static class InvestorsRoles
{
  /// <summary>
  /// Investor entity roles.
  /// </summary>
  public static class Investors
  {
    /// <summary>
    /// Role required to view investors.
    /// </summary>
    public const string View = "Investors.View";

    /// <summary>
    /// Role required to edit investors.
    /// </summary>
    public const string Edit = "Investors.Edit";

    /// <summary>
    /// Role required to delete investors.
    /// </summary>
    public const string Delete = "Investors.Delete";
  }

  /// <summary>
  /// Portfolio entity roles.
  /// </summary>
  public static class Portfolios
  {
    /// <summary>
    /// Role required to view portfolios.
    /// </summary>
    public const string View = "Portfolios.View";

    /// <summary>
    /// Role required to edit portfolios.
    /// </summary>
    public const string Edit = "Portfolios.Edit";

    /// <summary>
    /// Role required to delete portfolios.
    /// </summary>
    public const string Delete = "Portfolios.Delete";
  }

  /// <summary>
  /// Bank detail entity roles.
  /// </summary>
  public static class BankDetails
  {
    /// <summary>
    /// Role required to view bank details.
    /// </summary>
    public const string View = "BankDetails.View";

    /// <summary>
    /// Role required to edit bank details.
    /// </summary>
    public const string Edit = "BankDetails.Edit";

    /// <summary>
    /// Role required to delete bank details.
    /// </summary>
    public const string Delete = "BankDetails.Delete";
  }

  /// <summary>
  /// Document entity roles.
  /// </summary>
  public static class Documents
  {
    /// <summary>
    /// Role required to view documents.
    /// </summary>
    public const string View = "Documents.View";

    /// <summary>
    /// Role required to edit documents.
    /// </summary>
    public const string Edit = "Documents.Edit";

    /// <summary>
    /// Role required to delete documents.
    /// </summary>
    public const string Delete = "Documents.Delete";
  }

  /// <summary>
  /// Foreign tax entity roles.
  /// </summary>
  public static class ForeignTax
  {
    /// <summary>
    /// Role required to view foreign tax records.
    /// </summary>
    public const string View = "ForeignTax.View";

    /// <summary>
    /// Role required to edit foreign tax records.
    /// </summary>
    public const string Edit = "ForeignTax.Edit";

    /// <summary>
    /// Role required to delete foreign tax records.
    /// </summary>
    public const string Delete = "ForeignTax.Delete";
  }

  /// <summary>
  /// Investor history entity roles.
  /// </summary>
  public static class History
  {
    /// <summary>
    /// Role required to view investor history records.
    /// </summary>
    public const string View = "History.View";
  }

  /// <summary>
  /// Investor link entity roles.
  /// </summary>
  public static class Links
  {
    /// <summary>
    /// Role required to view investor links.
    /// </summary>
    public const string View = "Links.View";

    /// <summary>
    /// Role required to edit investor links.
    /// </summary>
    public const string Edit = "Links.Edit";

    /// <summary>
    /// Role required to delete investor links.
    /// </summary>
    public const string Delete = "Links.Delete";
  }

  /// <summary>
  /// Investor status history entity roles.
  /// </summary>
  public static class StatusHistory
  {
    /// <summary>
    /// Role required to view investor status history.
    /// </summary>
    public const string View = "StatusHistory.View";
  }

  /// <summary>
  /// Political sensitivity entity roles.
  /// </summary>
  public static class PoliticalSensitivities
  {
    /// <summary>
    /// Role required to view political sensitivity records.
    /// </summary>
    public const string View = "PoliticalSensitivities.View";

    /// <summary>
    /// Role required to edit political sensitivity records.
    /// </summary>
    public const string Edit = "PoliticalSensitivities.Edit";

    /// <summary>
    /// Role required to delete political sensitivity records.
    /// </summary>
    public const string Delete = "PoliticalSensitivities.Delete";
  }
}
