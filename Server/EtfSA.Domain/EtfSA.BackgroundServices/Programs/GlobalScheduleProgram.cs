namespace EtfSA.BackgroundServices.Programs;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using EtfSA.BackgroundServices.Models;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Investors.Models;
using EtfSA.Investors.Models.Models;
using EtfSA.Maintenance.Models.Models;
using EtfSA.Trades.Models;
using EtfSA.Trades.Models.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

/// <summary>
/// Scheduled program that submits pending trade batches and recurring contributions
/// to the TAU Global API.  Handles lump-sum purchases, withdrawals, switches, and
/// recurring contributions.  Corresponds to ServerProgramId = 3.
/// </summary>
public class GlobalScheduleProgram : Infrastructure.ScheduledProgramBase
{
  /// <summary>
  /// Initializes a new instance of the <see cref="GlobalScheduleProgram"/> class.
  /// </summary>
  public GlobalScheduleProgram(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<GlobalScheduleProgram> logger)
    : base(serviceScopeFactory, logger)
  {
  }

  /// <inheritdoc/>
  protected override int ServerProgramId => 3;

  /// <inheritdoc/>
  protected override string ProgramName => "Global Schedule Program";

  /// <inheritdoc/>
  protected override int DefaultIntervalMs => 180_000; // 3 minutes

  // ──────────────────────────────────────────────────────────
  // TAU media-type constants
  // ──────────────────────────────────────────────────────────
  private const string MediaTypeLumpSum = "application/vnd.net.lautus.gls.instruction.lumpsum.LumpSumContribution+json";
  private const string MediaTypeWithdrawal = "application/vnd.net.lautus.gls.instruction.withdrawal.WithdrawalInstruction+json";
  private const string MediaTypeSwitch = "application/vnd.net.lautus.gls.instruction.switche.SwitchInstruction+json";
  private const string MediaTypeRecurring = "application/vnd.net.lautus.gls.instruction.recurring.RecurringContribution+json";
  private const string MediaTypeBankAccount = "application/vnd.net.lautus.gls.party.bankaccount.BankAccount+json";
  private const string MediaTypeReference = "application/vnd.net.lautus.gls.common.Reference+json";
  private const string MediaTypeAmount = "application/vnd.net.lautus.gls.common.Amount+json";
  private const string MediaTypeUnit = "application/vnd.net.lautus.gls.common.Unit+json";
  private const string MediaTypeUnpaginatedList = "application/vnd.net.lautus.gls.common.UnpaginatedList+json";
  private const string MediaTypeInvestableChoice = "application/vnd.net.lautus.gls.investmentchoice.InvestableChoice+json";
  private const string MediaTypeInvestableSelection = "application/vnd.net.lautus.gls.instrument.InvestableSelection+json";
  private const string MediaTypeRaiseFunds = "application/vnd.net.lautus.gls.instruction.withdrawal.RaiseFunds+json";
  private const string MediaTypePayments = "application/vnd.net.lautus.gls.instruction.withdrawal.Payments+json";
  private const string MediaTypePercentagePaymentItem = "application/vnd.net.lautus.gls.instruction.withdrawal.PercentagePaymentItem+json";
  private const string MediaTypeFundRaisingAmount = "application/vnd.net.lautus.gls.common.FundRaisingAmount+json";

  // ──────────────────────────────────────────────────────────
  // Execution entry point
  // ──────────────────────────────────────────────────────────

  /// <inheritdoc/>
  protected override async Task ExecuteScheduledWorkAsync(
    IServiceProvider serviceProvider,
    CancellationToken cancellationToken)
  {
    var tradesDb = serviceProvider.GetRequiredService<TradesDbContext>();
    var investorsDb = serviceProvider.GetRequiredService<InvestorsDbContext>();
    var tauClient = serviceProvider.GetRequiredService<ITauApiClient>();

    await SubmitPurchasesAsync(tradesDb, investorsDb, tauClient, cancellationToken).ConfigureAwait(false);
    await SubmitSalesAsync(tradesDb, investorsDb, tauClient, cancellationToken).ConfigureAwait(false);
    await SubmitSwitchesAsync(tradesDb, investorsDb, tauClient, cancellationToken).ConfigureAwait(false);
    await SubmitRecurringContributionsAsync(tradesDb, investorsDb, tauClient, cancellationToken).ConfigureAwait(false);
  }

  // ──────────────────────────────────────────────────────────
  // Purchases (lump-sum contributions)
  // ──────────────────────────────────────────────────────────

  private async Task SubmitPurchasesAsync(
    TradesDbContext tradesDb,
    InvestorsDbContext investorsDb,
    ITauApiClient tauClient,
    CancellationToken ct)
  {
    var batches = await tradesDb.TradeBatches
      .Include(tradeBatch => tradeBatch.TradeType)
      .Include(tradeBatch => tradeBatch.PaymentMethod)
      .Include(tradeBatch => tradeBatch.TradeRequests)
        .ThenInclude(tradeRequest => tradeRequest.Instrument!)
          .ThenInclude(instrument => instrument.InvestableType)
      .Where(tradeBatch => tradeBatch.SubmittedDateTime == null
               && tradeBatch.CancelledDateTime == null
               && tradeBatch.TradeType!.TradeTypeName == "Purchase")
      .ToListAsync(ct).ConfigureAwait(false);

    if (batches.Count == 0)
    {
      return;
    }

    var portfolioIds = batches.Select(tradeBatch => tradeBatch.PortfolioId).Distinct().ToList();
    var portfolios = await investorsDb.Portfolios
      .Include(portfolio => portfolio.Investor!)
        .ThenInclude(investor => investor.BankDetails)
          .ThenInclude(bankDetail => bankDetail.Bank)
      .Include(portfolio => portfolio.Investor!)
        .ThenInclude(investor => investor.BankDetails)
          .ThenInclude(bankDetail => bankDetail.BankAccountType)
      .Where(portfolio => portfolioIds.Contains(portfolio.PortfolioId))
      .ToListAsync(ct).ConfigureAwait(false);

    var portfolioMap = portfolios.ToDictionary(portfolio => portfolio.PortfolioId);

    int submitted = 0;

    foreach (var batch in batches)
    {
      try
      {
        if (!portfolioMap.TryGetValue(batch.PortfolioId, out var portfolio))
        {
          await WriteLogAsync($"Purchase batch {batch.TradeBatchId}: portfolio {batch.PortfolioId} not found.").ConfigureAwait(false);
          continue;
        }

        if (string.IsNullOrEmpty(portfolio.ContractNumber))
        {
          await WriteLogAsync($"Purchase batch {batch.TradeBatchId}: no ContractNumber on portfolio {portfolio.PortfolioId}.").ConfigureAwait(false);
          continue;
        }

        if (string.IsNullOrEmpty(portfolio.TauContractOid))
        {
          await WriteLogAsync($"Purchase batch {batch.TradeBatchId}: no TauContractOid on portfolio {portfolio.PortfolioId}.").ConfigureAwait(false);
          continue;
        }

        var investor = portfolio.Investor!;

        // Prefer third-party bank details, then fall back to own account.
        var bankDetail = investor.BankDetails
          .Where(bd => !bd.OldInd)
          .OrderByDescending(bd => bd.ThirdPartyIDNo != null ? 1 : 0)
          .FirstOrDefault();

        if (bankDetail == null)
        {
          await WriteLogAsync($"Purchase batch {batch.TradeBatchId}: no active bank details for investor {investor.InvestorId}.").ConfigureAwait(false);
          continue;
        }

        bool isThirdParty = bankDetail.ThirdPartyIDNo != null;
        bool autoAdd = !isThirdParty;
        var bankOid = await ResolveBankOidAsync(
          tauClient, investorsDb, bankDetail, investor, portfolio.TauContractOid, autoAdd, ct).ConfigureAwait(false);

        if (isThirdParty && string.IsNullOrEmpty(bankOid))
        {
          await WriteLogAsync($"Purchase batch {batch.TradeBatchId}: third-party bank detail not found in TAU for investor {investor.InvestorId}. Skipping.").ConfigureAwait(false);
          continue;
        }

        var paymentMethodName = batch.PaymentMethod?.PaymentMethodName ?? "EFT";
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        if (paymentMethodName == "Direct Debit")
        {
          // One submission with percentage splits per instrument.
          var requests = batch.TradeRequests.ToList();
          var totalAmount = requests.Sum(tradeRequest => tradeRequest.Amount);

          if (totalAmount == 0m)
          {
            await WriteLogAsync($"Purchase batch {batch.TradeBatchId}: total amount is zero, skipping.").ConfigureAwait(false);
            continue;
          }

          var rawSplits = requests.ToDictionary(
            tradeRequest => tradeRequest.TradeRequestId,
            tradeRequest => Math.Round(tradeRequest.Amount / totalAmount * 100m, 2));

          var normalizedSplits = NormalizeSplitsTo100(rawSplits);

          var investableSelections = BuildInvestableSelections(
            requests.Select(tradeRequest => (tradeRequest.Instrument!, normalizedSplits[tradeRequest.TradeRequestId])));

          var request = BuildLumpSumRequest(
            portfolio.ContractNumber,
            today,
            totalAmount,
            paymentMethodName,
            investableSelections,
            bankOid);

          var linksResponse = await tauClient
            .PostAsync<TauLinksResponse>("/rest/instructions/lump_sum_contributions", request, MediaTypeLumpSum, ct)
            .ConfigureAwait(false);

          var selfLink = linksResponse?.Links.FirstOrDefault(link => link.Rel == "self")?.Href;
          var submitHref = linksResponse?.Links.FirstOrDefault(link => link.Rel == "submit_request")?.Href;

          if (!string.IsNullOrEmpty(submitHref))
          {
            await tauClient.FollowLinkAsync(submitHref, ct).ConfigureAwait(false);
          }

          foreach (var tr in requests)
          {
            tr.SelfLink = selfLink;
            tr.SubmittedDateTime = DateTime.UtcNow;
          }

          batch.SubmittedDateTime = DateTime.UtcNow;
          submitted++;
        }
        else
        {
          // EFT: submit each trade request individually at 100%.
          foreach (var tr in batch.TradeRequests)
          {
            var instrument = tr.Instrument!;
            var node = GetInstrumentTauNode(instrument);
            var value = GetInstrumentTauValue(instrument, node);

            var investableSelections = new TauInvestableSelections();
            investableSelections.Elements.Add(new TauInvestableElement
            {
              Investable = new TauRef { Id = $"urn:tau:natural:{node}:{value}" },
              PercentageAllocation = new TauAmount
              {
                Number = "100.00",
                Unit = new TauUnit { Code = "Percent" },
              },
            });

            var request = BuildLumpSumRequest(
              portfolio.ContractNumber,
              today,
              tr.Amount,
              paymentMethodName,
              investableSelections,
              bankOid: null);

            var linksResponse = await tauClient
              .PostAsync<TauLinksResponse>("/rest/instructions/lump_sum_contributions", request, MediaTypeLumpSum, ct)
              .ConfigureAwait(false);

            var selfLink = linksResponse?.Links.FirstOrDefault(link => link.Rel == "self")?.Href;
            var submitHref = linksResponse?.Links.FirstOrDefault(link => link.Rel == "submit_request")?.Href;

            if (!string.IsNullOrEmpty(submitHref))
            {
              await tauClient.FollowLinkAsync(submitHref, ct).ConfigureAwait(false);
            }

            tr.SelfLink = selfLink;
            tr.SubmittedDateTime = DateTime.UtcNow;
          }

          batch.SubmittedDateTime = DateTime.UtcNow;
          submitted++;
        }
      }
      catch (Exception ex)
      {
        batch.FailedSubmissionCount++;
        if (batch.FailedSubmissionCount >= 3)
        {
          batch.CancelledDateTime = DateTime.UtcNow;
          batch.CancelledReason = ex.Message;
          foreach (var tr in batch.TradeRequests)
          {
            tr.CancelledDateTime = DateTime.UtcNow;
            tr.CancelledReason = ex.Message;
          }
        }

        await WriteLogAsync($"Purchase batch {batch.TradeBatchId} error: {ex.Message}").ConfigureAwait(false);
      }
      finally
      {
        await tradesDb.SaveChangesAsync(ct).ConfigureAwait(false);
      }
    }

    await WriteLogAsync($"Purchases: {submitted} batch(es) submitted.").ConfigureAwait(false);
  }

  // ──────────────────────────────────────────────────────────
  // Sales (withdrawals)
  // ──────────────────────────────────────────────────────────

  private async Task SubmitSalesAsync(
    TradesDbContext tradesDb,
    InvestorsDbContext investorsDb,
    ITauApiClient tauClient,
    CancellationToken ct)
  {
    var batches = await tradesDb.TradeBatches
      .Include(tradeBatch => tradeBatch.TradeType)
      .Include(tradeBatch => tradeBatch.TradeRequests)
        .ThenInclude(tradeRequest => tradeRequest.Instrument!)
          .ThenInclude(instrument => instrument.InvestableType)
      .Where(tradeBatch => tradeBatch.SubmittedDateTime == null
               && tradeBatch.CancelledDateTime == null
               && tradeBatch.TradeType!.TradeTypeName == "Withdrawal")
      .ToListAsync(ct).ConfigureAwait(false);

    if (batches.Count == 0)
    {
      return;
    }

    var portfolioIds = batches.Select(tradeBatch => tradeBatch.PortfolioId).Distinct().ToList();
    var portfolios = await investorsDb.Portfolios
      .Include(portfolio => portfolio.Investor!)
        .ThenInclude(investor => investor.BankDetails)
          .ThenInclude(bankDetail => bankDetail.Bank)
      .Include(portfolio => portfolio.Investor!)
        .ThenInclude(investor => investor.BankDetails)
          .ThenInclude(bankDetail => bankDetail.BankAccountType)
      .Where(portfolio => portfolioIds.Contains(portfolio.PortfolioId))
      .ToListAsync(ct).ConfigureAwait(false);

    var portfolioMap = portfolios.ToDictionary(portfolio => portfolio.PortfolioId);

    int submitted = 0;

    foreach (var batch in batches)
    {
      try
      {
        if (!portfolioMap.TryGetValue(batch.PortfolioId, out var portfolio))
        {
          continue;
        }

        if (string.IsNullOrEmpty(portfolio.ContractNumber) || string.IsNullOrEmpty(portfolio.TauContractOid))
        {
          await WriteLogAsync($"Sale batch {batch.TradeBatchId}: missing ContractNumber or TauContractOid.").ConfigureAwait(false);
          continue;
        }

        var investor = portfolio.Investor!;

        // Withdrawals go to own (non-third-party) bank account only.
        var bankDetail = investor.BankDetails
          .Where(bd => !bd.OldInd && bd.ThirdPartyIDNo == null)
          .FirstOrDefault();

        if (bankDetail == null)
        {
          await WriteLogAsync($"Sale batch {batch.TradeBatchId}: no active own bank details.").ConfigureAwait(false);
          continue;
        }

        var bankOid = await ResolveBankOidAsync(
          tauClient, investorsDb, bankDetail, investor, portfolio.TauContractOid, autoAdd: true, ct).ConfigureAwait(false);

        if (string.IsNullOrEmpty(bankOid))
        {
          await WriteLogAsync($"Sale batch {batch.TradeBatchId}: could not resolve bank OID.").ConfigureAwait(false);
          continue;
        }

        var today = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var requests = batch.TradeRequests.ToList();

        // Determine if all sells are from a model portfolio.
        var investableTypeName = requests
          .Select(tradeRequest => tradeRequest.Instrument?.InvestableType?.InvestableTypeName?.ToLowerInvariant())
          .Distinct()
          .SingleOrDefault();

        var fundRaisingItems = new List<TauFundRaisingItem>();

        if (investableTypeName == "model_portfolio")
        {
          // Model portfolio: fetch composition splits from TAU.
          var availableResponse = await GetAggregatePortfolioAvailableAsync(
            tauClient, portfolio.TauContractOid, ct).ConfigureAwait(false);

          foreach (var tr in requests)
          {
            var modelInstrument = tr.Instrument!;
            var portfolio_entries = availableResponse?.PortfolioValues?.Elements?
              .Where(portfolioValue => portfolioValue.PortfolioName == modelInstrument.InstrumentName)
              .ToList() ?? [];

            foreach (var entry in portfolio_entries)
            {
              foreach (var unitValue in entry.UnitValues?.Elements ?? [])
              {
                var instrumentCode = unitValue.Instrument?.Code ?? string.Empty;
                var instrId = unitValue.Instrument?.Id ?? string.Empty;

                decimal amount;
                string unitCode;

                if (tr.Percentage > 0)
                {
                  amount = tr.Percentage;
                  unitCode = "Percent";
                }
                else
                {
                  amount = Math.Round(
                    (unitValue.PercentageOfPortfolio?.Number ?? 0m) * Math.Abs(tr.Amount) / 100m,
                    2);
                  unitCode = "ZAR";
                }

                fundRaisingItems.Add(new TauFundRaisingItem
                {
                  Amount = new TauAmount
                  {
                    Number = amount.ToString("0.00", CultureInfo.InvariantCulture),
                    Unit = new TauUnit { Code = unitCode },
                  },
                  Instrument = new TauRef { Id = $"urn:tau:natural:instrument:{instrumentCode}" },
                  Portfolio = new TauRef { Id = $"urn:tau:natural:model_portfolio:{modelInstrument.InstrumentName}" },
                });
              }
            }
          }
        }
        else
        {
          // Regular instruments — amount-based sells.
          foreach (var tr in requests.Where(tradeRequest => tradeRequest.NoOfUnits == 0))
          {
            var instrument = tr.Instrument!;
            var node = GetInstrumentTauNode(instrument);
            var value = GetInstrumentTauValue(instrument, node);

            fundRaisingItems.Add(new TauFundRaisingItem
            {
              Amount = new TauAmount
              {
                Number = Math.Abs(tr.Amount).ToString("0.00", CultureInfo.InvariantCulture),
                Unit = new TauUnit { Code = "ZAR" },
              },
              Instrument = new TauRef { Id = $"urn:tau:natural:{node}:{value}" },
              Portfolio = new TauRef { Id = "urn:tau:natural:portfolio:Instruments" },
            });
          }

          // Unit-based sells.
          foreach (var tr in requests.Where(tradeRequest => tradeRequest.NoOfUnits != 0))
          {
            var instrument = tr.Instrument!;
            var node = GetInstrumentTauNode(instrument);
            var value = GetInstrumentTauValue(instrument, node);

            fundRaisingItems.Add(new TauFundRaisingItem
            {
              Amount = new TauAmount
              {
                Number = Math.Abs(tr.NoOfUnits).ToString("0.000000", CultureInfo.InvariantCulture),
                Unit = new TauUnit { Code = instrument.InstrumentCode },
              },
              Instrument = new TauRef { Id = $"urn:tau:natural:{node}:{value}" },
              Portfolio = new TauRef { Id = "urn:tau:natural:portfolio:Instruments" },
            });
          }
        }

        var withdrawalRequest = new TauWithdrawalRequest
        {
          InstructionOwner = new TauRef { Id = $"urn:tau:natural:contract:{portfolio.ContractNumber}" },
          Type = new TauRef { Id = "urn:tau:natural:withdrawal_type:Withdrawal" },
          RaiseFunds = new TauRaiseFunds
          {
            FundRaisingItems = new TauFundRaisingItems { Elements = fundRaisingItems },
          },
          Payments = new TauPayments
          {
            PercentageItems = new TauPercentageItems
            {
              Elements =
              [
                new TauPercentagePaymentItem
                {
                  BankAccount = new TauRef { Id = $"urn:tau:persistent:{bankOid}:0" },
                  RequestedPaymentDate = today,
                },
              ],
            },
          },
        };

        var linksResponse = await tauClient
          .PostAsync<TauLinksResponse>("/rest/instructions/withdrawals", withdrawalRequest, MediaTypeWithdrawal, ct)
          .ConfigureAwait(false);

        var selfLink = linksResponse?.Links.FirstOrDefault(link => link.Rel == "self")?.Href;
        var submitHref = linksResponse?.Links.FirstOrDefault(link => link.Rel == "submit_request")?.Href;

        if (!string.IsNullOrEmpty(submitHref))
        {
          await tauClient.FollowLinkAsync(submitHref, ct).ConfigureAwait(false);
        }

        foreach (var tr in requests)
        {
          tr.SelfLink = selfLink;
          tr.SubmittedDateTime = DateTime.UtcNow;
        }

        batch.SubmittedDateTime = DateTime.UtcNow;
        submitted++;
      }
      catch (Exception ex)
      {
        batch.FailedSubmissionCount++;
        if (batch.FailedSubmissionCount >= 3)
        {
          batch.CancelledDateTime = DateTime.UtcNow;
          batch.CancelledReason = ex.Message;
          foreach (var tr in batch.TradeRequests)
          {
            tr.CancelledDateTime = DateTime.UtcNow;
            tr.CancelledReason = ex.Message;
          }
        }

        await WriteLogAsync($"Sale batch {batch.TradeBatchId} error: {ex.Message}").ConfigureAwait(false);
      }
      finally
      {
        await tradesDb.SaveChangesAsync(ct).ConfigureAwait(false);
      }
    }

    await WriteLogAsync($"Sales: {submitted} batch(es) submitted.").ConfigureAwait(false);
  }

  // ──────────────────────────────────────────────────────────
  // Switches
  // ──────────────────────────────────────────────────────────

  private async Task SubmitSwitchesAsync(
    TradesDbContext tradesDb,
    InvestorsDbContext investorsDb,
    ITauApiClient tauClient,
    CancellationToken ct)
  {
    var batches = await tradesDb.TradeBatches
      .Include(tradeBatch => tradeBatch.TradeType)
      .Include(tradeBatch => tradeBatch.TradeRequests)
        .ThenInclude(tradeRequest => tradeRequest.Instrument!)
          .ThenInclude(instrument => instrument.InvestableType)
      .Where(tradeBatch => tradeBatch.SubmittedDateTime == null
               && tradeBatch.CancelledDateTime == null
               && tradeBatch.TradeType!.TradeTypeName == "Switch")
      .ToListAsync(ct).ConfigureAwait(false);

    if (batches.Count == 0)
    {
      return;
    }

    var portfolioIds = batches.Select(tradeBatch => tradeBatch.PortfolioId).Distinct().ToList();
    var portfolios = await investorsDb.Portfolios
      .Where(portfolio => portfolioIds.Contains(portfolio.PortfolioId))
      .ToListAsync(ct).ConfigureAwait(false);

    var portfolioMap = portfolios.ToDictionary(portfolio => portfolio.PortfolioId);

    int submitted = 0;

    foreach (var batch in batches)
    {
      try
      {
        if (!portfolioMap.TryGetValue(batch.PortfolioId, out var portfolio))
        {
          continue;
        }

        if (string.IsNullOrEmpty(portfolio.ContractNumber) || string.IsNullOrEmpty(portfolio.TauContractOid))
        {
          await WriteLogAsync($"Switch batch {batch.TradeBatchId}: missing ContractNumber or TauContractOid.").ConfigureAwait(false);
          continue;
        }

        var requests = batch.TradeRequests.ToList();
        var buyRequests = requests.Where(tradeRequest => tradeRequest.Amount > 0).ToList();
        var sellRequests = requests.Where(tradeRequest => tradeRequest.Amount <= 0 || tradeRequest.NoOfUnits < 0).ToList();

        if (buyRequests.Count == 0 || sellRequests.Count == 0)
        {
          await WriteLogAsync($"Switch batch {batch.TradeBatchId}: no buy or sell requests.").ConfigureAwait(false);
          continue;
        }

        // Build buy percentage splits (normalised to 100).
        var totalBuyAmount = buyRequests.Sum(tradeRequest => tradeRequest.Amount);

        if (totalBuyAmount == 0m)
        {
          await WriteLogAsync($"Switch batch {batch.TradeBatchId}: total buy amount is zero, skipping.").ConfigureAwait(false);
          continue;
        }

        var rawBuySplits = buyRequests.ToDictionary(
          tradeRequest => tradeRequest.TradeRequestId,
          tradeRequest => Math.Round(tradeRequest.Amount / totalBuyAmount * 100m, 2));
        var buySplits = NormalizeSplitsTo100(rawBuySplits);
        var investableSelections = BuildInvestableSelections(
          buyRequests.Select(tradeRequest => (tradeRequest.Instrument!, buySplits[tradeRequest.TradeRequestId])));

        // Determine sell portfolio ID (persistent OID) from TAU.
        var sellPortfolioId = await GetSellPortfolioIdAsync(tauClient, portfolio.TauContractOid, ct).ConfigureAwait(false);

        // Determine sell investable type.
        var sellInvestableType = sellRequests
          .Select(tradeRequest => tradeRequest.Instrument?.InvestableType?.InvestableTypeName?.ToLowerInvariant())
          .Distinct()
          .SingleOrDefault();

        var sellItems = new List<TauSellItem>();

        if (sellInvestableType == "model_portfolio")
        {
          // Model portfolio sell: get splits from TAU portfolio/available.
          var tr = sellRequests.Single();
          var modelInstrument = tr.Instrument!;
          var availableResponse = await GetAggregatePortfolioAvailableAsync(
            tauClient, portfolio.TauContractOid, ct).ConfigureAwait(false);

          var portfolio_entries = availableResponse?.PortfolioValues?.Elements?
            .Where(portfolioValue => portfolioValue.PortfolioName == modelInstrument.InstrumentName)
            .ToList() ?? [];

          foreach (var entry in portfolio_entries)
          {
            foreach (var unitValue in entry.UnitValues?.Elements ?? [])
            {
              var instrumentCode = unitValue.Instrument?.Code ?? string.Empty;
              var instrId = unitValue.Instrument?.Id ?? string.Empty;

              decimal amount;
              string unitCode;

              if (tr.Percentage > 0)
              {
                amount = tr.Percentage;
                unitCode = "Percent";
              }
              else
              {
                amount = Math.Round(
                  (unitValue.PercentageOfPortfolio?.Number ?? 0m) * Math.Abs(tr.Amount) / 100m,
                  2);
                unitCode = "ZAR";
              }

              sellItems.Add(new TauSellItem
              {
                Amount = new TauAmount
                {
                  Number = amount.ToString("0.00", CultureInfo.InvariantCulture),
                  Unit = new TauUnit { Code = unitCode },
                },
                Instrument = new TauRef { Id = $"urn:tau:natural:instrument:{instrumentCode}" },
                Portfolio = new TauRef { Id = $"urn:tau:natural:model_portfolio:{modelInstrument.InstrumentName}" },
              });
            }
          }
        }
        else
        {
          // Regular instrument sells — amount-based.
          foreach (var tr in sellRequests.Where(tradeRequest => tradeRequest.NoOfUnits == 0 && tradeRequest.Amount < 0))
          {
            var instrument = tr.Instrument!;
            var node = GetInstrumentTauNode(instrument);
            var value = GetInstrumentTauValue(instrument, node);
            var portfolioRef = string.IsNullOrEmpty(sellPortfolioId)
              ? "urn:tau:natural:portfolio:Instruments"
              : $"urn:tau:persistent:{sellPortfolioId}:0";

            sellItems.Add(new TauSellItem
            {
              Amount = new TauAmount
              {
                Number = Math.Abs(tr.Amount).ToString("0.00", CultureInfo.InvariantCulture),
                Unit = new TauUnit { Code = "ZAR" },
              },
              Instrument = new TauRef { Id = $"urn:tau:natural:{node}:{value}" },
              Portfolio = new TauRef { Id = portfolioRef },
            });
          }

          // Unit-based sells.
          foreach (var tr in sellRequests.Where(tradeRequest => tradeRequest.NoOfUnits < 0))
          {
            var instrument = tr.Instrument!;
            var node = GetInstrumentTauNode(instrument);
            var value = GetInstrumentTauValue(instrument, node);
            var portfolioRef = string.IsNullOrEmpty(sellPortfolioId)
              ? "urn:tau:natural:portfolio:Instruments"
              : $"urn:tau:persistent:{sellPortfolioId}:0";

            sellItems.Add(new TauSellItem
            {
              Amount = new TauAmount
              {
                Number = Math.Abs(tr.NoOfUnits).ToString("0.000000", CultureInfo.InvariantCulture),
                Unit = new TauUnit { Code = instrument.InstrumentCode },
              },
              Instrument = new TauRef { Id = $"urn:tau:natural:{node}:{value}" },
              Portfolio = new TauRef { Id = portfolioRef },
            });
          }
        }

        var switchRequest = new TauSwitchRequest
        {
          InstructionOwner = new TauRef { Id = $"urn:tau:natural:contract:{portfolio.ContractNumber}" },
          Buys = new TauInvestableChoice { InvestableSelections = investableSelections },
          Sells = new TauSellItems { Elements = sellItems },
        };

        var linksResponse = await tauClient
          .PostAsync<TauLinksResponse>("/rest/instructions/switches", switchRequest, MediaTypeSwitch, ct)
          .ConfigureAwait(false);

        var selfLink = linksResponse?.Links.FirstOrDefault(link => link.Rel == "self")?.Href;
        var submitHref = linksResponse?.Links.FirstOrDefault(link => link.Rel == "submit_request")?.Href;

        if (!string.IsNullOrEmpty(submitHref))
        {
          await tauClient.FollowLinkAsync(submitHref, ct).ConfigureAwait(false);
        }

        foreach (var tr in requests)
        {
          tr.SelfLink = selfLink;
          tr.SubmittedDateTime = DateTime.UtcNow;
        }

        batch.SubmittedDateTime = DateTime.UtcNow;
        submitted++;
      }
      catch (Exception ex)
      {
        batch.FailedSubmissionCount++;
        if (batch.FailedSubmissionCount >= 3)
        {
          batch.CancelledDateTime = DateTime.UtcNow;
          batch.CancelledReason = ex.Message;
          foreach (var tr in batch.TradeRequests)
          {
            tr.CancelledDateTime = DateTime.UtcNow;
            tr.CancelledReason = ex.Message;
          }
        }

        await WriteLogAsync($"Switch batch {batch.TradeBatchId} error: {ex.Message}").ConfigureAwait(false);
      }
      finally
      {
        await tradesDb.SaveChangesAsync(ct).ConfigureAwait(false);
      }
    }

    await WriteLogAsync($"Switches: {submitted} batch(es) submitted.").ConfigureAwait(false);
  }

  // ──────────────────────────────────────────────────────────
  // Recurring contributions
  // ──────────────────────────────────────────────────────────

  private async Task SubmitRecurringContributionsAsync(
    TradesDbContext tradesDb,
    InvestorsDbContext investorsDb,
    ITauApiClient tauClient,
    CancellationToken ct)
  {
    // Step A: cancel active recurring contributions that have been ended locally.
    var toCancel = await tradesDb.RecurringTradeRequests
      .Include(recurringTradeRequest => recurringTradeRequest.Portfolio)
      .Where(recurringTradeRequest => recurringTradeRequest.EndDate != null && recurringTradeRequest.CancelSubmittedDateTime == null && recurringTradeRequest.SubmittedDateTime != null)
      .ToListAsync(ct).ConfigureAwait(false);

    var cancelPortfolioIds = toCancel.Select(recurringTradeRequest => recurringTradeRequest.PortfolioId).Distinct().ToList();
    var cancelPortfolios = await investorsDb.Portfolios
      .Where(portfolio => cancelPortfolioIds.Contains(portfolio.PortfolioId))
      .ToListAsync(ct).ConfigureAwait(false);
    var cancelPortfolioMap = cancelPortfolios.ToDictionary(portfolio => portfolio.PortfolioId);

    foreach (var rtr in toCancel)
    {
      try
      {
        if (!cancelPortfolioMap.TryGetValue(rtr.PortfolioId, out var portfolio))
        {
          continue;
        }

        if (string.IsNullOrEmpty(portfolio.TauContractOid))
        {
          continue;
        }

        await CancelRecurringContributionAsync(tauClient, portfolio.TauContractOid, ct).ConfigureAwait(false);
        rtr.CancelSubmittedDateTime = DateTime.UtcNow;
      }
      catch (Exception ex)
      {
        await WriteLogAsync($"Recurring cancel {rtr.RecurringTradeRequestId} error: {ex.Message}").ConfigureAwait(false);
      }
    }

    if (toCancel.Count > 0)
    {
      await tradesDb.SaveChangesAsync(ct).ConfigureAwait(false);
    }

    // Step B: submit new recurring contributions.
    var toSubmit = await tradesDb.RecurringTradeRequests
      .Include(recurringTradeRequest => recurringTradeRequest.DebitOrderFrequency)
      .Include(recurringTradeRequest => recurringTradeRequest.RecurringTradeRequestDetails)
        .ThenInclude(detail => detail.Instrument!)
          .ThenInclude(instrument => instrument.InvestableType)
      .Where(recurringTradeRequest => recurringTradeRequest.SubmittedDateTime == null && recurringTradeRequest.EndDate == null)
      .ToListAsync(ct).ConfigureAwait(false);

    if (toSubmit.Count == 0)
    {
      return;
    }

    var submitPortfolioIds = toSubmit.Select(recurringTradeRequest => recurringTradeRequest.PortfolioId).Distinct().ToList();
    var submitPortfolios = await investorsDb.Portfolios
      .Include(portfolio => portfolio.Investor!)
        .ThenInclude(investor => investor.BankDetails)
          .ThenInclude(bankDetail => bankDetail.Bank)
      .Include(portfolio => portfolio.Investor!)
        .ThenInclude(investor => investor.BankDetails)
          .ThenInclude(bankDetail => bankDetail.BankAccountType)
      .Where(portfolio => submitPortfolioIds.Contains(portfolio.PortfolioId))
      .ToListAsync(ct).ConfigureAwait(false);

    var submitPortfolioMap = submitPortfolios.ToDictionary(portfolio => portfolio.PortfolioId);

    int submitted = 0;

    foreach (var rtr in toSubmit)
    {
      try
      {
        if (!submitPortfolioMap.TryGetValue(rtr.PortfolioId, out var portfolio))
        {
          continue;
        }

        if (string.IsNullOrEmpty(portfolio.ContractNumber) || string.IsNullOrEmpty(portfolio.TauContractOid))
        {
          continue;
        }

        var details = rtr.RecurringTradeRequestDetails.ToList();
        if (details.Count == 0)
        {
          continue;
        }

        var investor = portfolio.Investor!;

        var bankDetail = investor.BankDetails
          .Where(bd => !bd.OldInd)
          .OrderByDescending(bd => bd.ThirdPartyIDNo != null ? 1 : 0)
          .FirstOrDefault();

        if (bankDetail == null)
        {
          continue;
        }

        bool isThirdParty = bankDetail.ThirdPartyIDNo != null;
        bool autoAdd = !isThirdParty;
        var bankOid = await ResolveBankOidAsync(
          tauClient, investorsDb, bankDetail, investor, portfolio.TauContractOid, autoAdd, ct).ConfigureAwait(false);

        if (isThirdParty && string.IsNullOrEmpty(bankOid))
        {
          await WriteLogAsync($"Recurring {rtr.RecurringTradeRequestId}: third-party bank not found in TAU. Skipping.").ConfigureAwait(false);
          continue;
        }

        if (string.IsNullOrEmpty(bankOid))
        {
          continue;
        }

        // Calculate the first future debit order day.
        var startDate = CalculateRecurringStartDate(rtr);

        var totalAmount = details.Sum(detail => detail.Amount);

        if (totalAmount == 0m)
        {
          await WriteLogAsync($"Recurring trade {rtr.RecurringTradeRequestId}: total amount is zero, skipping.").ConfigureAwait(false);
          continue;
        }

        var rawSplits = details.ToDictionary(
          detail => detail.RecurringTradeRequestDetailId,
          detail => Math.Round(detail.Amount / totalAmount * 100m, 2));
        var normalizedSplits = NormalizeSplitsTo100(rawSplits);

        var investableSelections = BuildInvestableSelections(
          details.Select(detail => (detail.Instrument!, normalizedSplits[detail.RecurringTradeRequestDetailId])));

        var frequencyName = rtr.DebitOrderFrequency?.DebitOrderFrequencyName ?? "Monthly";

        var recurringRequest = new TauRecurringRequest
        {
          StartDate = startDate,
          InitialContribution = new TauAmount
          {
            Number = totalAmount.ToString("0", CultureInfo.InvariantCulture),
            Unit = new TauUnit { Code = "ZAR" },
          },
          Frequency = new TauRef { Id = $"urn:tau:natural:frequency:{frequencyName}" },
          InvestableChoice = new TauInvestableChoice { InvestableSelections = investableSelections },
          BankAccount = new TauRef { Id = $"urn:tau:persistent:{bankOid}:0" },
        };

        var path = $"/rest/contracts/urn:tau:natural:contract:{portfolio.ContractNumber}/recurring_contributions";
        var linksResponse = await tauClient
          .PostAsync<TauLinksResponse>(path, recurringRequest, MediaTypeRecurring, ct)
          .ConfigureAwait(false);

        var submitHref = linksResponse?.Links.FirstOrDefault(link => link.Rel == "submit_request")?.Href;
        if (!string.IsNullOrEmpty(submitHref))
        {
          await tauClient.FollowLinkAsync(submitHref, ct).ConfigureAwait(false);
        }

        rtr.SubmittedDateTime = DateTime.UtcNow;
        submitted++;
      }
      catch (Exception ex)
      {
        await WriteLogAsync($"Recurring {rtr.RecurringTradeRequestId} error: {ex.Message}").ConfigureAwait(false);
      }
      finally
      {
        await tradesDb.SaveChangesAsync(ct).ConfigureAwait(false);
      }
    }

    await WriteLogAsync($"Recurring contributions: {submitted} submitted.").ConfigureAwait(false);
  }

  // ──────────────────────────────────────────────────────────
  // Helpers
  // ──────────────────────────────────────────────────────────

  /// <summary>
  /// Resolves the TAU bank account OID for an investor bank detail.
  /// If the OID is not already stored, looks it up via the contract options endpoint.
  /// If not found there and <paramref name="autoAdd"/> is true, registers the bank account.
  /// </summary>
  private async Task<string?> ResolveBankOidAsync(
    ITauApiClient tauClient,
    InvestorsDbContext investorsDb,
    InvestorBankDetail bankDetail,
    Investor investor,
    string tauContractOid,
    bool autoAdd,
    CancellationToken ct)
  {
    if (!string.IsNullOrEmpty(bankDetail.TauBankOid))
    {
      return bankDetail.TauBankOid;
    }

    // Look up via contract options.
    var optionsPath = $"/rest/instructions/lump_sum_contributions/options?contract_id=urn:tau:persistent:{tauContractOid}:0";
    var optionsResponse = await tauClient.GetAsync<TauContractOptionsResponse>(optionsPath, ct).ConfigureAwait(false);

    var oid = optionsResponse?.PaymentMethodBankAccounts?.Elements?
      .SelectMany(paymentMethod => paymentMethod.BankAccounts?.Elements ?? [])
      .Where(bankAccount => bankAccount.Text?.Contains(bankDetail.AccountNo) == true)
      .Select(bankAccount => bankAccount.AllIds?.FirstOrDefault()?.Split(':').ElementAtOrDefault(3))
      .FirstOrDefault(bankAccountId => bankAccountId != null);

    if (!string.IsNullOrEmpty(oid))
    {
      bankDetail.TauBankOid = oid;
      await investorsDb.SaveChangesAsync(ct).ConfigureAwait(false);
      return oid;
    }

    if (!autoAdd)
    {
      return null;
    }

    // Register the bank account in TAU.
    var accountType = bankDetail.BankAccountType?.GlobalBankAccountType?.ToLowerInvariant()
                   ?? bankDetail.BankAccountType?.BankAccountTypeName?.ToLowerInvariant()
                   ?? string.Empty;
    var holderName = $"{bankDetail.FirstName} {bankDetail.Surname}".Trim();
    if (string.IsNullOrWhiteSpace(holderName))
    {
      holderName = bankDetail.AccountName ?? bankDetail.AccountNo;
    }

    var bankAccountRequest = new TauBankAccountRequest
    {
      AccountHolderName = holderName,
      AccountNumber = bankDetail.AccountNo,
      AccountType = new TauRef { Id = $"urn:tau:natural:bank_account_type:{accountType}" },
      Bank = new TauRef { Id = $"urn:tau:natural:bank:{bankDetail.Bank?.BankName ?? string.Empty}" },
      Branch = new TauRef { Id = $"urn:tau:natural:branch:{bankDetail.BranchCode}" },
      Description = holderName,
      Owner = new TauRef { Id = $"urn:tau:natural:person:{investor.IDNumber ?? string.Empty}" },
    };

    var postLinksResponse = await tauClient
      .PostAsync<TauLinksResponse>("/rest/bank_accounts", bankAccountRequest, MediaTypeBankAccount, ct)
      .ConfigureAwait(false);

    var submitHref = postLinksResponse?.Links.FirstOrDefault(link => link.Rel == "submit_request")?.Href;
    if (string.IsNullOrEmpty(submitHref))
    {
      return null;
    }

    var submitResponse = await tauClient
      .PostAsync<TauBankAccountSubmitResponse>(submitHref, new { }, ct)
      .ConfigureAwait(false);

    var newOid = submitResponse?.Subject?.Id?.Split(':').ElementAtOrDefault(3);
    if (!string.IsNullOrEmpty(newOid))
    {
      bankDetail.TauBankOid = newOid;
      await investorsDb.SaveChangesAsync(ct).ConfigureAwait(false);
    }

    return newOid;
  }

  /// <summary>
  /// Fetches the aggregate portfolio available from TAU for model-portfolio split calculations.
  /// </summary>
  private static Task<TauPortfolioAvailableResponse?> GetAggregatePortfolioAvailableAsync(
    ITauApiClient tauClient,
    string tauContractOid,
    CancellationToken ct)
  {
    var today = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    var path = $"/rest/contracts/urn:tau:persistent:{tauContractOid}:0/portfolio/available/?cash=Yes&date={today}";
    return tauClient.GetAsync<TauPortfolioAvailableResponse>(path, ct);
  }

  /// <summary>
  /// Fetches the persistent sell-portfolio ID from TAU (used for switch sell portfolio references).
  /// </summary>
  private static async Task<string?> GetSellPortfolioIdAsync(
    ITauApiClient tauClient,
    string tauContractOid,
    CancellationToken ct)
  {
    var today = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    var path = $"/rest/contracts/urn:tau:persistent:{tauContractOid}:0/portfolio/total/?cash=Yes&date={today}";
    var response = await tauClient.GetAsync<TauPortfolioAvailableResponse>(path, ct).ConfigureAwait(false);

    return response?.PortfolioValues?.Elements?
      .FirstOrDefault(portfolioValue => portfolioValue.PortfolioName == "Instruments")?
      .PortfolioIdeal?.Id?.Split(':').ElementAtOrDefault(3);
  }

  /// <summary>
  /// Cancels the active recurring contribution on a TAU contract.
  /// </summary>
  private static async Task CancelRecurringContributionAsync(
    ITauApiClient tauClient,
    string tauContractOid,
    CancellationToken ct)
  {
    // Get contract model to find the all_recurring_contributions link.
    var contractModel = await tauClient
      .GetAsync<TauContractModelResponse>($"/rest/contracts/urn:tau:persistent:{tauContractOid}:0", ct)
      .ConfigureAwait(false);

    var recurringHref = contractModel?.Links?.FirstOrDefault(link => link.Rel == "all_recurring_contributions")?.Href;
    if (string.IsNullOrEmpty(recurringHref))
    {
      return;
    }

    // Get the list of recurring contributions and find the active one (no end_date).
    var recurringList = await tauClient.GetAsync<TauRecurringContributionList>(recurringHref, ct).ConfigureAwait(false);
    var active = recurringList?.Elements?.FirstOrDefault(element => string.IsNullOrEmpty(element.EndDate));
    if (active == null)
    {
      return;
    }

    var terminateHref = active.Links?.FirstOrDefault(link => link.Rel == "terminate_v2")?.Href;
    if (string.IsNullOrEmpty(terminateHref))
    {
      return;
    }

    TauTerminationRequest terminationBody;

    if (string.IsNullOrEmpty(active.LastProcessedDate))
    {
      // Never processed — TAU will delete the recurring contribution entirely.
      terminationBody = new TauTerminationRequest();
    }
    else if (DateTime.TryParse(active.NextCollectionDate, out var nextCollection))
    {
      terminationBody = new TauTerminationRequest
      {
        TerminationDate = nextCollection.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
      };
    }
    else
    {
      return;
    }

    var terminateLinksResponse = await tauClient
      .PostAsync<TauLinksResponse>(terminateHref, terminationBody, ct)
      .ConfigureAwait(false);

    var submitHref = terminateLinksResponse?.Links.FirstOrDefault(link => link.Rel == "submit_request")?.Href;
    if (!string.IsNullOrEmpty(submitHref))
    {
      await tauClient.FollowLinkAsync(submitHref, ct).ConfigureAwait(false);
    }
  }

  // ──────────────────────────────────────────────────────────
  // Static utility helpers
  // ──────────────────────────────────────────────────────────

  private static string GetInstrumentTauNode(Instrument? instrument)
    => instrument?.InvestableType?.InvestableTypeName?.ToLowerInvariant() ?? "instrument";

  private static string GetInstrumentTauValue(Instrument instrument, string node)
    => node == "instrument" ? instrument.InstrumentCode : instrument.InstrumentName;

  private static TauInvestableSelections BuildInvestableSelections(
    IEnumerable<(Instrument instrument, decimal percentage)> splits)
  {
    var selections = new TauInvestableSelections();
    foreach (var (instrument, percentage) in splits)
    {
      var node = GetInstrumentTauNode(instrument);
      var value = GetInstrumentTauValue(instrument, node);
      selections.Elements.Add(new TauInvestableElement
      {
        Investable = new TauRef { Id = $"urn:tau:natural:{node}:{value}" },
        PercentageAllocation = new TauAmount
        {
          Number = Math.Abs(percentage).ToString("0.00", CultureInfo.InvariantCulture),
          Unit = new TauUnit { Code = "Percent" },
        },
      });
    }

    return selections;
  }

  private static Dictionary<TKey, decimal> NormalizeSplitsTo100<TKey>(
    Dictionary<TKey, decimal> splits)
    where TKey : notnull
  {
    var result = splits.ToDictionary(kv => kv.Key, kv => kv.Value);
    var total = result.Values.Sum();

    if (total != 100m)
    {
      var maxKey = result.OrderByDescending(kv => kv.Value).First().Key;
      result[maxKey] += 100m - total;
    }

    return result;
  }

  private static TauLumpSumRequest BuildLumpSumRequest(
    string contractNumber,
    string today,
    decimal amount,
    string paymentMethodName,
    TauInvestableSelections investableSelections,
    string? bankOid)
  {
    return new TauLumpSumRequest
    {
      InstructionOwner = new TauRef { Id = $"urn:tau:natural:contract:{contractNumber}" },
      InvestableChoice = new TauInvestableChoice { InvestableSelections = investableSelections },
      ContributionDate = today,
      ContributionType = new TauRef { Id = "urn:tau:natural:premium_type:Single Investment" },
      LumpSumAmount = new TauAmount
      {
        Number = amount.ToString("0.00", CultureInfo.InvariantCulture),
        Unit = new TauUnit { Code = "ZAR" },
      },
      MethodOfPayment = new TauRef { Id = $"urn:tau:natural:payment_method:{paymentMethodName}" },
      BankAccount = string.IsNullOrEmpty(bankOid)
        ? null
        : new TauRef { Id = $"urn:tau:persistent:{bankOid}:0" },
      DepositDate = today,
    };
  }

  private static string CalculateRecurringStartDate(RecurringTradeRequest rtr)
  {
    var now = DateTime.UtcNow;
    var baseDate = rtr.StartDate ?? now;
    var day = Math.Min(rtr.DebitOrderDay, DateTime.DaysInMonth(baseDate.Year, baseDate.Month));
    var startDate = new DateTime(baseDate.Year, baseDate.Month, day);

    while (startDate <= now)
    {
      startDate = startDate.AddMonths(1);
    }

    return startDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
  }

}
