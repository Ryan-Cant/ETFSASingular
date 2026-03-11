namespace EtfSA.Reporting.Contracts.Dtos;

using System;

/// <summary>
/// Distribution record from the TAU transaction summary report.
/// Matches the VB RODistribution shape.
/// </summary>
public class DistributionDto
{
  public string PolicyNo { get; set; } = string.Empty;

  public string TransactionType { get; set; } = string.Empty;

  public DateTime SettlementDate { get; set; }

  public string InstrumentName { get; set; } = string.Empty;

  public string InstrumentCode { get; set; } = string.Empty;

  public decimal Amount { get; set; }

  public decimal WithholdingTax { get; set; }
}
