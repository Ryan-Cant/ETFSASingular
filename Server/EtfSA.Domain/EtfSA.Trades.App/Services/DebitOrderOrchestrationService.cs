namespace EtfSA.Trades.App.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Neo.Model.Exceptions;
using EtfSA.Core.Models.Dtos;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Integrations.Contracts.Dtos.Tau;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Security.Contracts.Services;
using EtfSA.Trades.Contracts.Dtos;
using EtfSA.Trades.Contracts.Services;
using EtfSA.Trades.Models.Models;

/// <summary>
/// Orchestrates debit order operations, matching VB InvestorIntegration recurring trade logic.
/// Three-tier pattern: reuse unsent → terminate active submitted → check TAU → create new.
/// </summary>
public class DebitOrderOrchestrationService(
  ITauApiClient tauApiClient,
  IOtpService otpService,
  IInvestorQueryService investorQueryService,
  ITradesQueryService tradesQueryService,
  ITradesCommandService tradesCommandService) : IDebitOrderOrchestrationService
{
  private static readonly int[] AllowedDays = [1, 7, 15, 25];
  private const int MonthlyFrequencyId = 1;

  /// <inheritdoc/>
  public async Task<RecurringTradeRequestResponse?> GetDebitOrderDetailsAsync(
    int investorId, int portfolioTypeId, CancellationToken cancellationToken)
  {
    var portfolio = await GetPortfolioAsync(investorId, portfolioTypeId).ConfigureAwait(false);
    if (portfolio == null)
    {
      return null;
    }

    // Check for unsent local recurring trade requests first
    var localRequests = await tradesQueryService
      .GetRecurringTradeRequestsForPortfolioAsync(portfolio.PortfolioId)
      .ConfigureAwait(false);

    var unsent = localRequests.FirstOrDefault(request => !request.IsSubmitted);
    if (unsent != null)
    {
      var details = await tradesQueryService
        .GetRecurringTradeRequestDetailsAsync(unsent.RecurringTradeRequestId)
        .ConfigureAwait(false);

      return new RecurringTradeRequestResponse
      {
        DebitOrderDay = unsent.DebitOrderDay,
        Instruments = details.Select(detail => new RecurringInstrumentDetail
        {
          InstrumentId = detail.InstrumentId,
          InstrumentName = detail.InstrumentName,
          Amount = detail.Amount,
        }).ToList(),
        TotalDebitOrderAmount = details.Sum(detail => detail.Amount),
      };
    }

    // Fall back to TAU active contribution
    var contractNumber = await GetContractNumberAsync(investorId, portfolioTypeId).ConfigureAwait(false);
    if (string.IsNullOrEmpty(contractNumber))
    {
      return null;
    }

    var contribution = await GetActiveContributionAsync(contractNumber, cancellationToken).ConfigureAwait(false);
    if (contribution == null)
    {
      return null;
    }

    return MapContributionToResponse(contribution);
  }

  /// <inheritdoc/>
  public async Task<ApiResponse> CreateDebitOrderAsync(
    RecurringTradeRequestPostRequest request, CancellationToken cancellationToken)
  {
    await otpService.VerifyOtpAsync(request.InvestorId, request.Otp).ConfigureAwait(false);

    var portfolio = await GetPortfolioAsync(request.InvestorId, request.PortfolioTypeId).ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Portfolio not found.");

    // Three-tier lookup: find or create the RTR
    var rtr = await FindOrCreateRecurringTradeRequestAsync(
      portfolio.PortfolioId, request, cancellationToken).ConfigureAwait(false);

    // Set properties
    rtr.DebitOrderDay = request.DebitOrderDay;
    rtr.DebitOrderFrequencyId = MonthlyFrequencyId;

    // Upsert instrument details
    foreach (var instrument in request.SelectedInstruments)
    {
      var existing = rtr.RecurringTradeRequestDetails
        .FirstOrDefault(detail => detail.InstrumentId == instrument.InstrumentId);

      if (existing != null)
      {
        existing.Amount = Math.Abs(instrument.Amount);
      }
      else
      {
        rtr.RecurringTradeRequestDetails.Add(new RecurringTradeRequestDetail
        {
          InstrumentId = instrument.InstrumentId,
          Amount = Math.Abs(instrument.Amount),
        });
      }
    }

    await tradesCommandService.SaveRecurringTradeRequestAsync(rtr).ConfigureAwait(false);
    return ApiResponse.Ok();
  }

  /// <inheritdoc/>
  public async Task<ApiResponse> CancelDebitOrderInstrumentAsync(
    RecurringTradeRequestCancelRequest request, CancellationToken cancellationToken)
  {
    var portfolio = await GetPortfolioAsync(request.InvestorId, request.PortfolioTypeId).ConfigureAwait(false)
      ?? throw new InvalidDomainOperationException("Portfolio not found.");

    var localRequests = await tradesQueryService
      .GetRecurringTradeRequestsForPortfolioAsync(portfolio.PortfolioId)
      .ConfigureAwait(false);

    // Find unsent RTR
    var unsent = localRequests.FirstOrDefault(request => !request.IsSubmitted);
    if (unsent == null)
    {
      throw new InvalidDomainOperationException("No active debit order found to cancel from.");
    }

    var details = await tradesQueryService
      .GetRecurringTradeRequestDetailsAsync(unsent.RecurringTradeRequestId)
      .ConfigureAwait(false);

    var detailToRemove = details.FirstOrDefault(detail => detail.InstrumentId == request.InstrumentId);
    if (detailToRemove == null)
    {
      throw new InvalidDomainOperationException("Instrument not found in debit order.");
    }

    await tradesCommandService
      .DeleteRecurringTradeRequestDetailAsync(detailToRemove.RecurringTradeRequestDetailId)
      .ConfigureAwait(false);

    return ApiResponse.Ok();
  }

  /// <inheritdoc/>
  public List<DebitOrderDayResponse> GetAllowedDays()
  {
    return AllowedDays.Select(day => new DebitOrderDayResponse
    {
      DayOfMonth = day,
      Description = $"{AddOrdinalSuffix(day)} of the month",
    }).ToList();
  }

  /// <inheritdoc/>
  public async Task<List<TauDebitOrderResponse>> GetHistoricalDebitOrdersAsync(
    int investorId, int portfolioTypeId, CancellationToken cancellationToken)
  {
    var contractNumber = await GetContractNumberAsync(investorId, portfolioTypeId).ConfigureAwait(false);
    if (string.IsNullOrEmpty(contractNumber))
    {
      return [];
    }

    var result = new List<TauDebitOrderResponse>();
    var contractPath = $"urn:tau:natural:contract:{contractNumber}";

    // Recurring contributions
    var recurring = await tauApiClient
      .GetAsync<TauRecurringContributions>($"/rest/contracts/{contractPath}/recurring_contributions", cancellationToken)
      .ConfigureAwait(false);

    if (recurring?.Elements != null)
    {
      foreach (var element in recurring.Elements)
      {
        result.Add(new TauDebitOrderResponse
        {
          SelfLink = element.Links?.Self?.Href,
          StartDate = element.StartDate,
          Amount = element.NextCollectionAmount?.Number ?? element.InitialContribution?.Number ?? 0m,
        });
      }
    }

    // Lump-sum contributions (direct debit only)
    var lumpSum = await tauApiClient
      .GetAsync<TauLumpSumContributions>($"/rest/contracts/{contractPath}/lump_sum_contributions", cancellationToken)
      .ConfigureAwait(false);

    if (lumpSum?.Elements != null)
    {
      foreach (var element in lumpSum.Elements.Where(lumpSumElement =>
        string.Equals(lumpSumElement.MethodOfPayment, "Direct Debit", StringComparison.OrdinalIgnoreCase) &&
        lumpSumElement.Started == true))
      {
        result.Add(new TauDebitOrderResponse
        {
          SelfLink = element.Links?.Self?.Href,
          StartDate = element.StartDate,
          Amount = element.InitialContribution?.Number ?? 0m,
        });
      }
    }

    return result;
  }

  private async Task<RecurringTradeRequest> FindOrCreateRecurringTradeRequestAsync(
    int portfolioId, RecurringTradeRequestPostRequest request, CancellationToken cancellationToken)
  {
    var localRequests = await tradesQueryService
      .GetRecurringTradeRequestsForPortfolioAsync(portfolioId)
      .ConfigureAwait(false);

    // Tier 1: Reuse unsent RTR
    var unsent = localRequests.FirstOrDefault(request => !request.IsSubmitted);
    if (unsent != null)
    {
      // Load full entity for modification
      return await LoadRecurringTradeRequestEntityAsync(unsent.RecurringTradeRequestId).ConfigureAwait(false)
        ?? throw new InvalidDomainOperationException("Failed to load recurring trade request.");
    }

    // Tier 2: Active submitted RTR exists — terminate it, create new
    var activeSubmitted = localRequests.FirstOrDefault(request => request.IsSubmitted && request.IsActive);
    if (activeSubmitted != null)
    {
      var existing = await LoadRecurringTradeRequestEntityAsync(activeSubmitted.RecurringTradeRequestId).ConfigureAwait(false);
      if (existing != null)
      {
        existing.EndDate = DateTime.UtcNow;
        await tradesCommandService.SaveRecurringTradeRequestAsync(existing).ConfigureAwait(false);
      }

      return new RecurringTradeRequest
      {
        PortfolioId = portfolioId,
        DebitOrderFrequencyId = MonthlyFrequencyId,
      };
    }

    // Tier 3: Check TAU for active contribution
    var contractNumber = await GetContractNumberForPortfolioAsync(portfolioId).ConfigureAwait(false);
    if (!string.IsNullOrEmpty(contractNumber))
    {
      var activeContrib = await GetActiveContributionAsync(contractNumber, cancellationToken).ConfigureAwait(false);
      if (activeContrib != null)
      {
        // Create a cancelled placeholder so GlobalScheduleProgram will submit cancellation to TAU
        var placeholder = new RecurringTradeRequest
        {
          PortfolioId = portfolioId,
          DebitOrderFrequencyId = MonthlyFrequencyId,
          DebitOrderDay = activeContrib.ContributionDay ?? 1,
          EndDate = DateTime.UtcNow,
          SubmittedDateTime = DateTime.UtcNow,
        };
        await tradesCommandService.SaveRecurringTradeRequestAsync(placeholder).ConfigureAwait(false);
      }
    }

    // Create new RTR
    return new RecurringTradeRequest
    {
      PortfolioId = portfolioId,
      DebitOrderFrequencyId = MonthlyFrequencyId,
    };
  }

  private async Task<TauRecurringContributionElement?> GetActiveContributionAsync(
    string contractNumber, CancellationToken cancellationToken)
  {
    var contributions = await tauApiClient
      .GetAsync<TauRecurringContributions>(
        $"/rest/contracts/urn:tau:natural:contract:{contractNumber}/recurring_contributions",
        cancellationToken)
      .ConfigureAwait(false);

    return contributions?.Elements?.FirstOrDefault(element => element.EndDate == null);
  }

  private RecurringTradeRequestResponse MapContributionToResponse(TauRecurringContributionElement contribution)
  {
    var instruments = new List<RecurringInstrumentDetail>();
    var totalAmount = contribution.NextCollectionAmount?.Number ?? 0m;

    if (contribution.InvestableChoice?.InvestableSelections?.Elements != null)
    {
      foreach (var selection in contribution.InvestableChoice.InvestableSelections.Elements)
      {
        var instrumentName = selection.Investable?.Text ?? string.Empty;
        var percentage = selection.PercentageAllocation?.Number ?? 0m;
        var amount = totalAmount * percentage / 100m;

        instruments.Add(new RecurringInstrumentDetail
        {
          InstrumentName = instrumentName,
          Amount = Math.Round(amount, 2),
        });
      }
    }

    return new RecurringTradeRequestResponse
    {
      DebitOrderDay = contribution.ContributionDay ?? 0,
      Instruments = instruments,
      TotalDebitOrderAmount = totalAmount,
    };
  }

  private async Task<EtfSA.Investors.Models.Queries.PortfolioLookup?> GetPortfolioAsync(int investorId, int portfolioTypeId)
  {
    var portfolios = await investorQueryService
      .GetPortfoliosForInvestorAsync(investorId)
      .ConfigureAwait(false);
    return portfolios.FirstOrDefault(portfolio => portfolio.PortfolioTypeId == portfolioTypeId);
  }

  private async Task<string?> GetContractNumberAsync(int investorId, int portfolioTypeId)
  {
    var portfolio = await GetPortfolioAsync(investorId, portfolioTypeId).ConfigureAwait(false);
    if (portfolio == null)
    {
      return null;
    }

    return await GetContractNumberForPortfolioAsync(portfolio.PortfolioId).ConfigureAwait(false);
  }

  private async Task<string?> GetContractNumberForPortfolioAsync(int portfolioId)
  {
    var portfolioEntity = await investorQueryService.GetPortfolioAsync(portfolioId).ConfigureAwait(false);
    return portfolioEntity?.ContractNumber;
  }

  private Task<RecurringTradeRequest?> LoadRecurringTradeRequestEntityAsync(int recurringTradeRequestId)
  {
    // Use the query service to get lookup, then load full entity via command service
    // The command service's SaveRecurringTradeRequestAsync handles insert/update
    return tradesQueryService
      .GetRecurringTradeRequestEntityAsync(recurringTradeRequestId);
  }

  private static string AddOrdinalSuffix(int day)
  {
    if (day is >= 11 and <= 13)
    {
      return $"{day}th";
    }

    return (day % 10) switch
    {
      1 => $"{day}st",
      2 => $"{day}nd",
      3 => $"{day}rd",
      _ => $"{day}th",
    };
  }
}
