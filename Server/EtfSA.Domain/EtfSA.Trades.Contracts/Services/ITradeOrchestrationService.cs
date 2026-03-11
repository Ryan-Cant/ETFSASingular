namespace EtfSA.Trades.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Core.Models.Dtos;
using EtfSA.Trades.Contracts.Dtos;

/// <summary>
/// Orchestrates trade request creation with OTP verification and validation.
/// </summary>
public interface ITradeOrchestrationService
{
  /// <summary>
  /// Creates a purchase trade batch after OTP verification and validation.
  /// </summary>
  Task<ApiResponse> CreatePurchaseAsync(PurchaseRequest request);

  /// <summary>
  /// Creates a sale (withdrawal) trade batch after OTP verification and validation.
  /// </summary>
  Task<ApiResponse> CreateSaleAsync(SaleRequest request);

  /// <summary>
  /// Creates a switch trade batch after OTP verification and validation.
  /// </summary>
  Task<ApiResponse> CreateSwitchAsync(SwitchRequest request);
}
