namespace EtfSA.Reporting.App.Reports.DebitOrderMandate;

using System;
using System.Collections.Generic;

/// <summary>
/// Model containing all data needed to render the Debit Order Mandate PDF.
/// </summary>
public class DebitOrderMandateModel
{
  /// <summary>
  /// Gets or sets the investor's full name.
  /// </summary>
  public string InvestorFullName { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the investor's physical address (comma-separated).
  /// </summary>
  public string Address { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the bank account description from TAU.
  /// </summary>
  public string BankDetails { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the investor's ID number (used for PDF password).
  /// </summary>
  public string IdNumber { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the debit order line items.
  /// </summary>
  public List<DebitOrderItem> DebitOrders { get; set; } = [];

  /// <summary>
  /// Gets or sets the date the mandate was generated.
  /// </summary>
  public DateTime GeneratedDate { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// A single debit order line item within the mandate.
/// </summary>
public class DebitOrderItem
{
  /// <summary>
  /// Gets or sets the debit order date.
  /// </summary>
  public string DebitOrderDate { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the collection frequency (e.g. "Once-off", "Monthly").
  /// </summary>
  public string CollectionFrequency { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the rand amount for this line item.
  /// </summary>
  public decimal Amount { get; set; }

  /// <summary>
  /// Gets or sets the instrument/fund name.
  /// </summary>
  public string Instrument { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the OTP timestamp (for once-off debit orders).
  /// </summary>
  public string? OtpTimestamp { get; set; }
}
