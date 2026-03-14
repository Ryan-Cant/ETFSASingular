namespace EtfSA.Trades.App.Services;

using System;
using System.Linq;
using System.Threading.Tasks;
using Neo.Model.Exceptions;
using EtfSA.Core.Models.Dtos;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Security.Contracts.Services;
using EtfSA.Trades.Contracts.Dtos;
using EtfSA.Trades.Contracts.Services;
using EtfSA.Trades.Models.Models;

/// <summary>
/// Orchestrates trade request creation with OTP verification, investor validation,
/// and trade batch assembly. Matches VB InvestorIntegration purchase/sale/switch logic.
/// </summary>
public class TradeOrchestrationService(
  IOtpService otpService,
  IInvestorQueryService investorQueryService,
  ITradesCommandService tradesCommandService) : ITradeOrchestrationService
{
  private const int FicaVerifiedStatusId = 8;

  /// <inheritdoc/>
  public async Task<ApiResponse> CreatePurchaseAsync(PurchaseRequest request)
  {
    await otpService.VerifyOtpAsync(request.InvestorId, request.Otp).ConfigureAwait(false);
    await AssertReadyToInvestAsync(request.InvestorId).ConfigureAwait(false);

    if (request.SelectedInstruments == null || request.SelectedInstruments.Count == 0)
    {
      throw new InvalidDomainOperationException("At least one instrument must be selected.");
    }

    var portfolio = await GetPortfolioForTypeAsync(request.InvestorId, request.PortfolioTypeId).ConfigureAwait(false);

    var tradeBatch = new TradeBatch
    {
      PortfolioId = portfolio.PortfolioId,
      TradeTypeId = (int)TradeTypeEnum.Purchase,
      PaymentMethodId = request.PaymentMethodId,
      CreatedDate = DateTime.UtcNow,
    };

    foreach (var instrument in request.SelectedInstruments)
    {
      tradeBatch.TradeRequests.Add(new TradeRequest
      {
        InstrumentId = instrument.InstrumentId,
        Amount = Math.Abs(instrument.Amount),
        RequestDateTime = DateTime.UtcNow,
        SourceOfFundsId = request.SourceOfFundsId,
        SourceOfFundsAdditionalInfo = request.SourceOfFundsAdditionalInfo,
      });
    }

    var result = await tradesCommandService.SaveTradeBatchAsync(tradeBatch).ConfigureAwait(false);
    return ApiResponse.Ok();
  }

  /// <inheritdoc/>
  public async Task<ApiResponse> CreateSaleAsync(SaleRequest request)
  {
    await otpService.VerifyOtpAsync(request.InvestorId, request.Otp).ConfigureAwait(false);
    await AssertReadyToInvestAsync(request.InvestorId).ConfigureAwait(false);

    var portfolio = await GetPortfolioForTypeAsync(request.InvestorId, request.PortfolioTypeId).ConfigureAwait(false);

    var tradeBatch = new TradeBatch
    {
      PortfolioId = portfolio.PortfolioId,
      TradeTypeId = (int)TradeTypeEnum.Withdrawal,
      CreatedDate = DateTime.UtcNow,
    };

    tradeBatch.TradeRequests.Add(new TradeRequest
    {
      InstrumentId = request.InstrumentId,
      Amount = -Math.Abs(request.Amount),
      RequestDateTime = DateTime.UtcNow,
    });

    var result = await tradesCommandService.SaveTradeBatchAsync(tradeBatch).ConfigureAwait(false);
    return ApiResponse.Ok();
  }

  /// <inheritdoc/>
  public async Task<ApiResponse> CreateSwitchAsync(SwitchRequest request)
  {
    await otpService.VerifyOtpAsync(request.InvestorId, request.Otp).ConfigureAwait(false);
    await AssertReadyToInvestAsync(request.InvestorId).ConfigureAwait(false);

    if (request.SwitchToInstrumentDetails == null || request.SwitchToInstrumentDetails.Count == 0)
    {
      throw new InvalidDomainOperationException("At least one target instrument must be specified.");
    }

    var portfolio = await GetPortfolioForTypeAsync(request.InvestorId, request.PortfolioTypeId).ConfigureAwait(false);

    var tradeBatch = new TradeBatch
    {
      PortfolioId = portfolio.PortfolioId,
      TradeTypeId = (int)TradeTypeEnum.Switch,
      CreatedDate = DateTime.UtcNow,
    };

    // FROM leg — negative amount
    tradeBatch.TradeRequests.Add(new TradeRequest
    {
      InstrumentId = request.InstrumentIdFrom,
      Amount = -Math.Abs(request.Amount),
      RequestDateTime = DateTime.UtcNow,
    });

    // TO legs — positive amounts
    foreach (var target in request.SwitchToInstrumentDetails)
    {
      tradeBatch.TradeRequests.Add(new TradeRequest
      {
        InstrumentId = target.InstrumentId,
        Amount = Math.Abs(Math.Round(target.Amount, 2)),
        RequestDateTime = DateTime.UtcNow,
      });
    }

    var result = await tradesCommandService.SaveTradeBatchAsync(tradeBatch).ConfigureAwait(false);
    return ApiResponse.Ok();
  }

  private async Task AssertReadyToInvestAsync(int investorId)
  {
    var investor = await investorQueryService.GetInvestorAsync(investorId).ConfigureAwait(false);
    if (investor == null)
    {
      throw new InvalidDomainOperationException("Investor not found.");
    }

    if (investor.InvestorStatusId < FicaVerifiedStatusId)
    {
      throw new InvalidDomainOperationException("Investor is not ready to invest. FICA verification is required.");
    }
  }

  private async Task<EtfSA.Investors.Models.Queries.PortfolioLookup> GetPortfolioForTypeAsync(int investorId, int portfolioTypeId)
  {
    var portfolios = await investorQueryService
      .GetPortfoliosForInvestorAsync(investorId)
      .ConfigureAwait(false);

    var match = portfolios.FirstOrDefault(portfolio => portfolio.PortfolioTypeId == portfolioTypeId)
      ?? throw new InvalidDomainOperationException($"Portfolio not found for type {portfolioTypeId}.");
    return match;
  }

  /// <summary>
  /// Trade type IDs matching the TradeType lookup table.
  /// </summary>
  private enum TradeTypeEnum
  {
    Purchase = 1,
    Withdrawal = 2,
    Switch = 3,
  }
}
