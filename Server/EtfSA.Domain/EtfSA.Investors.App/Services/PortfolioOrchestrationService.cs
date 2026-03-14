namespace EtfSA.Investors.App.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EtfSA.Integrations.Contracts.Dtos.Tau;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Investors.Contracts.Dtos;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models;
using EtfSA.Investors.Models.Models;
using EtfSA.Trades.Contracts.Services;
using EtfSA.Trades.Models.Queries;

/// <summary>
/// Orchestrates portfolio operations involving the TAU Global API.
/// </summary>
public class PortfolioOrchestrationService(
  InvestorsDbContext investorsDb,
  ITauApiClient tauApiClient,
  ITradesQueryService tradesQueryService
) : IPortfolioOrchestrationService
{
  private readonly InvestorsDbContext investorsDb = investorsDb;
  private readonly ITauApiClient tauApiClient = tauApiClient;
  private readonly ITradesQueryService tradesQueryService = tradesQueryService;

  /// <inheritdoc/>
  public async Task<PortfolioBalanceResponse?> GetPortfolioBalanceAsync(
    int investorId,
    int portfolioTypeId,
    CancellationToken cancellationToken)
  {
    var portfolio = await GetPortfolioAsync(investorId, portfolioTypeId, cancellationToken)
      .ConfigureAwait(false);
    if (portfolio?.TauContractOid == null || portfolio.ContractNumber == null)
    {
      return null;
    }

    var contractUrn = $"urn:tau:persistent:{portfolio.TauContractOid}:0";
    var contractNumberUrn = $"urn:tau:natural:contract:{portfolio.ContractNumber}";
    var today = DateTime.Today.ToString("yyyy-MM-dd");

    // Fetch available balance from TAU
    var available = await this.tauApiClient.GetAsync<TauAggregatePortfolioValue>(
        $"/rest/contracts/{contractUrn}/portfolio/available/?cash=Yes&date={today}",
        cancellationToken)
      .ConfigureAwait(false);

    // Fetch total balance from TAU
    var total = await this.tauApiClient.GetAsync<TauAggregatePortfolioValue>(
        $"/rest/contracts/{contractUrn}/portfolio/total/?cash=Yes&date={today}",
        cancellationToken)
      .ConfigureAwait(false);

    // Fetch IRR
    var commencementDate = (portfolio.ContractCreatedDate ?? portfolio.TermsAcceptedDate ?? DateTime.Today)
      .ToString("yyyy-MM-dd");
    var xirr = await this.tauApiClient.GetAsync<TauXirrResult>(
        $"/rest/contracts/{contractNumberUrn}/xirr/?start_date={commencementDate}&end_date={today}",
        cancellationToken)
      .ConfigureAwait(false);

    // Fetch contributions for net contributions + current tax year
    var (netContributions, currentTaxYearContributions) =
      await GetContributionsAsync(portfolio.ContractNumber, cancellationToken)
        .ConfigureAwait(false);

    // Build response from TAU data
    var response = BuildBalanceResponse(
      portfolio, available, total, xirr,
      netContributions, currentTaxYearContributions);

    // Merge local pending trades
    var pendingTrades = await this.tradesQueryService
      .GetPendingTradeRequestsForPortfolioAsync(portfolio.PortfolioId)
      .ConfigureAwait(false);
    MergePendingTrades(response, pendingTrades);

    return response;
  }

  /// <inheritdoc/>
  public async Task<GraphDataResponse?> GetGraphDataAsync(
    int investorId,
    int portfolioTypeId,
    GraphDataCriteria criteria,
    CancellationToken cancellationToken)
  {
    var portfolio = await GetPortfolioAsync(investorId, portfolioTypeId, cancellationToken)
      .ConfigureAwait(false);
    if (portfolio?.TauContractOid == null)
    {
      return null;
    }

    var contractUrn = $"urn:tau:persistent:{portfolio.TauContractOid}:0";
    var frequency = criteria.Frequency.ToString().ToLowerInvariant();
    var fromDate = criteria.FromDate.ToString("yyyy-MM-dd");
    var toDate = criteria.ToDate.ToString("yyyy-MM-dd");

    var history = await this.tauApiClient.GetAsync<TauPortfolioHistory>(
        $"/rest/contracts/{contractUrn}/portfolio/total/?cash=No&frequency={frequency}&date={fromDate}&stop_date={toDate}",
        cancellationToken)
      .ConfigureAwait(false);

    if (history == null)
    {
      return null;
    }

    return BuildGraphDataResponse(criteria, history);
  }

  /// <inheritdoc/>
  public async Task CreateAndSignPortfolioAsync(
    int investorId,
    int portfolioTypeId,
    CancellationToken cancellationToken)
  {
    var portfolio = await GetPortfolioAsync(investorId, portfolioTypeId, cancellationToken)
      .ConfigureAwait(false);
    if (portfolio == null)
    {
      // Create the portfolio first
      portfolio = new Portfolio
      {
        InvestorId = investorId,
        PortfolioTypeId = portfolioTypeId,
        PrimaryInd = false,
        ReinvestDividends = false,
      };
      this.investorsDb.Portfolios.Add(portfolio);
    }

    portfolio.TermsAcceptedDate = DateTime.UtcNow;
    await this.investorsDb.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
  }

  private Task<Portfolio?> GetPortfolioAsync(
    int investorId,
    int portfolioTypeId,
    CancellationToken cancellationToken)
  {
    return this.investorsDb.Portfolios
      .Include(portfolio => portfolio.PortfolioType)
      .FirstOrDefaultAsync(
        portfolio => portfolio.InvestorId == investorId
          && portfolio.PortfolioTypeId == portfolioTypeId
          && portfolio.ClosedDate == null,
        cancellationToken);
  }

  private async Task<(decimal NetContributions, decimal CurrentTaxYearContributions)>
    GetContributionsAsync(string contractNumber, CancellationToken cancellationToken)
  {
    try
    {
      var contributions = await this.tauApiClient.GetAsync<TauTaxFreeContributions>(
          $"/rest/contracts/urn:tau:natural:contract:{contractNumber}/contributions",
          cancellationToken)
        .ConfigureAwait(false);

      if (contributions?.Elements == null || contributions.Elements.Count == 0)
      {
        return (0m, 0m);
      }

      var validStates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        { "Done", "Busy", "AwaitingCashConfirmation" };

      decimal netContributions = 0m;
      decimal currentTaxYearContributions = 0m;
      var currentTaxYear = GetCurrentTaxYear();

      foreach (var element in contributions.Elements)
      {
        foreach (var contribution in element.Contributions?.Elements ?? [])
        {
          if (!validStates.Contains(contribution.InstructionState ?? ""))
          {
            continue;
          }

          var amount = contribution.Premium?.Number ?? 0m;
          netContributions += amount;

          if (element.TaxYear?.Name != null
            && int.TryParse(element.TaxYear.Name, out var taxYear)
            && taxYear == currentTaxYear)
          {
            currentTaxYearContributions += amount;
          }
        }
      }

      return (netContributions, currentTaxYearContributions);
    }
    catch
    {
      return (0m, 0m);
    }
  }

  private static PortfolioBalanceResponse BuildBalanceResponse(
    Portfolio portfolio,
    TauAggregatePortfolioValue? available,
    TauAggregatePortfolioValue? total,
    TauXirrResult? xirr,
    decimal netContributions,
    decimal currentTaxYearContributions)
  {
    var response = new PortfolioBalanceResponse
    {
      PortfolioID = portfolio.PortfolioId,
      PortfolioTypeID = portfolio.PortfolioTypeId,
      TaxFreeInd = portfolio.PortfolioType?.TaxFree ?? false,
      CashAvailable = available?.CashValue?.Total?.Number ?? 0m,
      AvailableBalance = available?.Total?.Number ?? 0m,
      TotalBalance = total?.Total?.Number ?? 0m,
      ValuationDate = available?.ValuationDate ?? DateTime.Today,
      IRR = xirr?.AnnualisedXirr?.Number ?? 0m,
      NetContributions = netContributions,
      CurrentTaxYearContributions = currentTaxYearContributions,
    };

    // Parse instruments from 'available' endpoint
    var instruments = new Dictionary<string, PortfolioInstrumentBalance>(
      StringComparer.OrdinalIgnoreCase);

    if (available?.PortfolioValues?.Elements != null)
    {
      foreach (var portfolioElement in available.PortfolioValues.Elements)
      {
        var isModelPortfolio = !string.Equals(
          portfolioElement.PortfolioName, "Instruments",
          StringComparison.OrdinalIgnoreCase);

        if (isModelPortfolio)
        {
          var ins = new PortfolioInstrumentBalance
          {
            Instrument = portfolioElement.PortfolioName ?? "",
            InstrumentCode = portfolioElement.PortfolioName ?? "",
            IsModelPortfolio = true,
            ValueAvailable = portfolioElement.Value?.Number ?? 0m,
          };
          instruments[ins.InstrumentCode] = ins;
        }
        else if (portfolioElement.UnitValues?.Elements != null)
        {
          foreach (var uv in portfolioElement.UnitValues.Elements)
          {
            var code = uv.Instrument?.Code ?? uv.Instrument?.Name ?? "";
            var ins = new PortfolioInstrumentBalance
            {
              Instrument = uv.Instrument?.Name ?? "",
              InstrumentCode = code,
              Price = uv.Price?.Number ?? 0m,
              UnitsAvailable = uv.Units?.Number ?? 0m,
              ValueAvailable = uv.Value?.Number ?? uv.ValueAvailable?.Number ?? 0m,
              PriceDate = uv.PriceDate ?? DateTime.Today,
            };
            instruments[code] = ins;
          }
        }
      }
    }

    // Enrich from 'total' endpoint
    if (total?.PortfolioValues?.Elements != null)
    {
      // Extract cash reserved from total.cash_value.cash_values
      if (total.CashValue?.CashValues?.Elements != null)
      {
        foreach (var cv in total.CashValue.CashValues.Elements)
        {
          if (string.Equals(cv.Type, "Not Available", StringComparison.OrdinalIgnoreCase))
          {
            response.CashReserved = cv.Value?.Number ?? 0m;
          }
        }
      }

      foreach (var portfolioElement in total.PortfolioValues.Elements)
      {
        var isModelPortfolio = !string.Equals(
          portfolioElement.PortfolioName, "Instruments",
          StringComparison.OrdinalIgnoreCase);

        if (portfolioElement.UnitValues?.Elements == null)
        {
          continue;
        }

        foreach (var uv in portfolioElement.UnitValues.Elements)
        {
          var code = isModelPortfolio
            ? (portfolioElement.PortfolioName ?? "")
            : (uv.Instrument?.Code ?? uv.Instrument?.Name ?? "");

          if (instruments.TryGetValue(code, out var ins))
          {
            ins.UnitsTotal = uv.Units?.Number ?? 0m;
            ins.ValueTotal = uv.Value?.Number ?? 0m;
            ins.UnitsReserved = ins.UnitsTotal - ins.UnitsAvailable;
            ins.ValueReserved = ins.ValueTotal - ins.ValueAvailable;
          }
        }
      }
    }

    response.Instruments = instruments.Values.ToList();
    return response;
  }

  private static void MergePendingTrades(
    PortfolioBalanceResponse response,
    IReadOnlyList<TradeRequestLookup> pendingTrades)
  {
    if (pendingTrades.Count == 0)
    {
      return;
    }

    foreach (var trade in pendingTrades)
    {
      var ins = response.Instruments.FirstOrDefault(instrument =>
        string.Equals(instrument.Instrument, trade.InstrumentName, StringComparison.OrdinalIgnoreCase)
        || string.Equals(instrument.InstrumentCode, trade.InstrumentName, StringComparison.OrdinalIgnoreCase));

      if (ins != null)
      {
        ins.UnitsPending += trade.NoOfUnits;
        ins.ValuePending += trade.Amount;
        response.PendingBalance += trade.Amount;
      }
      else
      {
        // Instrument not in TAU yet — add as pending-only entry
        response.Instruments.Add(new PortfolioInstrumentBalance
        {
          Instrument = trade.InstrumentName,
          InstrumentCode = trade.InstrumentName,
          UnitsPending = trade.NoOfUnits,
          ValuePending = trade.Amount,
        });
        response.PendingBalance += trade.Amount;
      }
    }
  }

  private static GraphDataResponse BuildGraphDataResponse(
    GraphDataCriteria criteria,
    TauPortfolioHistory history)
  {
    var response = new GraphDataResponse
    {
      Criteria = criteria,
    };

    var seriesMap = new Dictionary<string, InstrumentSeries>(
      StringComparer.OrdinalIgnoreCase);

    foreach (var valueAtDate in history.Elements)
    {
      // Add total
      response.Totals.Add(new TimeValue
      {
        ValueDate = valueAtDate.ValuationDate,
        Value = valueAtDate.Total?.Number ?? 0m,
      });

      // Process each portfolio's instruments
      if (valueAtDate.PortfolioValues?.Elements == null)
      {
        continue;
      }

      foreach (var portfolioValues in valueAtDate.PortfolioValues.Elements)
      {
        if (portfolioValues.Instruments?.Elements == null)
        {
          continue;
        }

        foreach (var instrBalance in portfolioValues.Instruments.Elements)
        {
          var code = instrBalance.Instrument?.Code ?? "";
          if (string.IsNullOrEmpty(code))
          {
            continue;
          }

          if (!seriesMap.TryGetValue(code, out var series))
          {
            series = new InstrumentSeries
            {
              InstrumentCode = code,
              InstrumentName = instrBalance.Instrument?.Name ?? code,
            };
            seriesMap[code] = series;
          }

          series.Values.Add(new TimeValue
          {
            ValueDate = valueAtDate.ValuationDate,
            Price = instrBalance.Price?.Number ?? 0m,
            Value = instrBalance.Value?.Number ?? 0m,
          });
        }
      }
    }

    // Filter out instruments with no positive values
    response.Instruments = seriesMap.Values
      .Where(series => series.Values.Any(timeValue => timeValue.Value > 0))
      .ToList();

    return response;
  }

  private static int GetCurrentTaxYear()
  {
    var now = DateTime.Today;
    // SA tax year runs March to February
    return now.Month >= 3 ? now.Year + 1 : now.Year;
  }
}
