namespace EtfSA.Trades.Contracts.Dtos;

using System.Collections.Generic;
using System.Text.Json.Serialization;

/// <summary>
/// Response DTO matching the React Cart model shape (camelCase via VB API convention).
/// </summary>
public class CartResponse
{
  [JsonPropertyName("portfolioID")]
  public int PortfolioId { get; set; }

  [JsonPropertyName("sourceOfFundsID")]
  public int? SourceOfFundsId { get; set; }

  [JsonPropertyName("sourceOfFundsDescription")]
  public string? SourceOfFundsDescription { get; set; }

  [JsonPropertyName("investmentType")]
  public int InvestmentType { get; set; }

  [JsonPropertyName("paymentMethodID")]
  public int PaymentMethodId { get; set; }

  [JsonPropertyName("debitOrderDay")]
  public int? DebitOrderDay { get; set; }

  [JsonPropertyName("sourceOfFundsDescriptionRequired")]
  public bool SourceOfFundsDescriptionRequired { get; set; }

  [JsonPropertyName("cartDetails")]
  public List<CartDetailResponse> CartDetails { get; set; } = [];
}

/// <summary>
/// Cart detail response DTO.
/// </summary>
public class CartDetailResponse
{
  [JsonPropertyName("cartDetailID")]
  public int CartDetailId { get; set; }

  [JsonPropertyName("cartID")]
  public int CartId { get; set; }

  [JsonPropertyName("instrumentID")]
  public int InstrumentId { get; set; }

  [JsonPropertyName("amount")]
  public decimal Amount { get; set; }
}

/// <summary>
/// Request DTO for creating or updating a cart (matches React Cart model shape).
/// </summary>
public class CartRequest
{
  [JsonPropertyName("portfolioID")]
  public int PortfolioId { get; set; }

  [JsonPropertyName("sourceOfFundsID")]
  public int? SourceOfFundsId { get; set; }

  [JsonPropertyName("sourceOfFundsDescription")]
  public string? SourceOfFundsDescription { get; set; }

  [JsonPropertyName("investmentType")]
  public int InvestmentType { get; set; }

  [JsonPropertyName("paymentMethodID")]
  public int PaymentMethodId { get; set; }

  [JsonPropertyName("debitOrderDay")]
  public int? DebitOrderDay { get; set; }

  [JsonPropertyName("cartDetails")]
  public List<CartDetailRequest> CartDetails { get; set; } = [];
}

/// <summary>
/// Cart detail request DTO.
/// </summary>
public class CartDetailRequest
{
  [JsonPropertyName("instrumentID")]
  public int InstrumentId { get; set; }

  [JsonPropertyName("amount")]
  public decimal Amount { get; set; }
}
