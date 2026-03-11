namespace EtfSA.Trades.Contracts.Dtos;

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

/// <summary>
/// Response for current debit order details.
/// </summary>
public class RecurringTradeRequestResponse
{
  [JsonPropertyName("DebitOrderDay")]
  public int DebitOrderDay { get; set; }

  [JsonPropertyName("Instruments")]
  public List<RecurringInstrumentDetail> Instruments { get; set; } = [];

  [JsonPropertyName("TotalDebitOrderAmount")]
  public decimal TotalDebitOrderAmount { get; set; }
}

/// <summary>
/// Instrument detail within a recurring trade request.
/// </summary>
public class RecurringInstrumentDetail
{
  [JsonPropertyName("InstrumentID")]
  public int InstrumentId { get; set; }

  [JsonPropertyName("InstrumentName")]
  public string InstrumentName { get; set; } = string.Empty;

  [JsonPropertyName("Amount")]
  public decimal Amount { get; set; }
}

/// <summary>
/// Request to create a recurring trade request (debit order).
/// </summary>
public class RecurringTradeRequestPostRequest
{
  [JsonPropertyName("InvestorID")]
  public int InvestorId { get; set; }

  [JsonPropertyName("PortfolioTypeID")]
  public int PortfolioTypeId { get; set; }

  [JsonPropertyName("DebitOrderDay")]
  public int DebitOrderDay { get; set; }

  [JsonPropertyName("OTP")]
  public string Otp { get; set; } = string.Empty;

  [JsonPropertyName("SourceOfFundsID")]
  public int? SourceOfFundsId { get; set; }

  [JsonPropertyName("SourceOfFundsAdditionalInfo")]
  public string? SourceOfFundsAdditionalInfo { get; set; }

  [JsonPropertyName("SelectedInstruments")]
  public List<InstrumentDetailDto> SelectedInstruments { get; set; } = [];
}

/// <summary>
/// Request to cancel an instrument from a recurring trade request.
/// </summary>
public class RecurringTradeRequestCancelRequest
{
  [JsonPropertyName("InvestorID")]
  public int InvestorId { get; set; }

  [JsonPropertyName("PortfolioTypeID")]
  public int PortfolioTypeId { get; set; }

  [JsonPropertyName("InstrumentID")]
  public int InstrumentId { get; set; }
}

/// <summary>
/// Allowed debit order day of month.
/// </summary>
public class DebitOrderDayResponse
{
  [JsonPropertyName("DayOfMonth")]
  public int DayOfMonth { get; set; }

  [JsonPropertyName("Description")]
  public string Description { get; set; } = string.Empty;
}

/// <summary>
/// Historical debit order from TAU.
/// </summary>
public class TauDebitOrderResponse
{
  [JsonPropertyName("SelfLink")]
  public string? SelfLink { get; set; }

  [JsonPropertyName("StartDate")]
  public DateTime? StartDate { get; set; }

  [JsonPropertyName("Amount")]
  public decimal Amount { get; set; }
}
