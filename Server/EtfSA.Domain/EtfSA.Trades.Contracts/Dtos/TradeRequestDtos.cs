namespace EtfSA.Trades.Contracts.Dtos;

using System.Collections.Generic;
using System.Text.Json.Serialization;

/// <summary>
/// Request to purchase instruments.
/// </summary>
public class PurchaseRequest
{
  [JsonPropertyName("InvestorID")]
  public int InvestorId { get; set; }

  [JsonPropertyName("PortfolioTypeID")]
  public int PortfolioTypeId { get; set; }

  [JsonPropertyName("PaymentMethodID")]
  public int PaymentMethodId { get; set; }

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
/// Request to sell an instrument.
/// </summary>
public class SaleRequest
{
  [JsonPropertyName("InvestorID")]
  public int InvestorId { get; set; }

  [JsonPropertyName("PortfolioTypeID")]
  public int PortfolioTypeId { get; set; }

  [JsonPropertyName("InstrumentID")]
  public int InstrumentId { get; set; }

  [JsonPropertyName("Amount")]
  public decimal Amount { get; set; }

  [JsonPropertyName("OTP")]
  public string Otp { get; set; } = string.Empty;
}

/// <summary>
/// Request to switch between instruments.
/// </summary>
public class SwitchRequest
{
  [JsonPropertyName("InvestorID")]
  public int InvestorId { get; set; }

  [JsonPropertyName("PortfolioTypeID")]
  public int PortfolioTypeId { get; set; }

  [JsonPropertyName("InstrumentID_From")]
  public int InstrumentIdFrom { get; set; }

  [JsonPropertyName("SwitchToInstrumentDetails")]
  public List<InstrumentDetailDto> SwitchToInstrumentDetails { get; set; } = [];

  [JsonPropertyName("Amount")]
  public decimal Amount { get; set; }

  [JsonPropertyName("OTP")]
  public string Otp { get; set; } = string.Empty;
}

/// <summary>
/// An instrument with an amount for trade requests.
/// </summary>
public class InstrumentDetailDto
{
  [JsonPropertyName("InstrumentID")]
  public int InstrumentId { get; set; }

  [JsonPropertyName("Amount")]
  public decimal Amount { get; set; }
}
