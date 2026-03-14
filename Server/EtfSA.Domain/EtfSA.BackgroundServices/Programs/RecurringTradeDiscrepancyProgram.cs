namespace EtfSA.BackgroundServices.Programs;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using EtfSA.BackgroundServices.Models;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Investors.Models;
using EtfSA.Trades.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

/// <summary>
/// Compares Hub recurring trade requests against TAU debit orders and logs mismatches.
/// Excel report generation and email notification deferred until an Excel library is chosen.
/// Corresponds to ServerProgramId = 11.
/// </summary>
public class RecurringTradeDiscrepancyProgram : Infrastructure.ScheduledProgramBase
{
  private const string JobName = "RecurringTradeDiscrepancy";
  private static readonly Regex InstrumentCodeRegex = new(@"\((.*?)\)", RegexOptions.Compiled);

  /// <summary>
  /// Initializes a new instance of the <see cref="RecurringTradeDiscrepancyProgram"/> class.
  /// </summary>
  public RecurringTradeDiscrepancyProgram(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<RecurringTradeDiscrepancyProgram> logger)
    : base(serviceScopeFactory, logger)
  {
  }

  /// <inheritdoc/>
  protected override int ServerProgramId => 11;

  /// <inheritdoc/>
  protected override string ProgramName => "Recurring Trade Discrepancy Program";

  /// <inheritdoc/>
  protected override int DefaultIntervalMs => 3_600_000; // 1 hour

  /// <inheritdoc/>
  protected override async Task ExecuteScheduledWorkAsync(
    IServiceProvider serviceProvider,
    CancellationToken cancellationToken)
  {
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var tauApiClient = serviceProvider.GetRequiredService<ITauApiClient>();
    var tradesDb = serviceProvider.GetRequiredService<TradesDbContext>();
    var investorsDb = serviceProvider.GetRequiredService<InvestorsDbContext>();

    var tauConnectionString = configuration.GetConnectionString("TauConnection");
    if (string.IsNullOrEmpty(tauConnectionString))
    {
      await WriteLogAsync("TauConnection connection string is not configured. Skipping run.").ConfigureAwait(false);
      return;
    }

    // Step 1: Load TAU contract list from stored proc.
    var tauContracts = await GetTauContractListAsync(tauConnectionString).ConfigureAwait(false);
    await WriteLogAsync($"Loaded {tauContracts.Count} TAU contracts.").ConfigureAwait(false);

    // Step 2: Load Hub recurring trade requests (submitted + active).
    var hubRequests = await tradesDb.RecurringTradeRequests
      .Include(recurringTradeRequest => recurringTradeRequest.RecurringTradeRequestDetails)
        .ThenInclude(detail => detail.Instrument)
      .Include(recurringTradeRequest => recurringTradeRequest.Portfolio)
        .ThenInclude(portfolio => portfolio!.PortfolioType)
      .Include(recurringTradeRequest => recurringTradeRequest.Portfolio)
        .ThenInclude(portfolio => portfolio!.Investor)
          .ThenInclude(investor => investor!.BankDetails)
            .ThenInclude(bankDetail => bankDetail.Bank)
      .Where(recurringTradeRequest => recurringTradeRequest.SubmittedDateTime != null && recurringTradeRequest.EndDate == null)
      .AsNoTracking()
      .ToListAsync(cancellationToken)
      .ConfigureAwait(false);

    await WriteLogAsync($"Loaded {hubRequests.Count} active submitted Hub recurring trade requests.").ConfigureAwait(false);

    // Build lookup: ContractNo → Hub recurring trade request.
    var hubByContract = new Dictionary<string, List<EtfSA.Trades.Models.Models.RecurringTradeRequest>>();
    foreach (var req in hubRequests)
    {
      var contractNo = req.Portfolio?.ContractNumber;
      if (string.IsNullOrEmpty(contractNo))
      {
        continue;
      }

      if (!hubByContract.TryGetValue(contractNo, out var list))
      {
        list = [];
        hubByContract[contractNo] = list;
      }

      list.Add(req);
    }

    var discrepancies = new List<DiscrepancyItem>();
    var processedContracts = new HashSet<string>();

    // Step 3: For each TAU contract, check for mismatches.
    foreach (var contract in tauContracts)
    {
      if (string.IsNullOrEmpty(contract.ContractNo))
      {
        continue;
      }

      processedContracts.Add(contract.ContractNo);
      bool hubHasRecords = hubByContract.ContainsKey(contract.ContractNo);

      // Fetch TAU active recurring contributions.
      List<TauRecurringContributionItem> tauContributions;
      try
      {
        tauContributions = await GetTauRecurringContributionsAsync(tauApiClient, contract.ContractNo, cancellationToken).ConfigureAwait(false);
      }
      catch (Exception ex)
      {
        await WriteLogAsync($"Failed to fetch TAU contributions for contract {contract.ContractNo}: {ex.Message}").ConfigureAwait(false);
        continue;
      }

      bool tauHasRecords = tauContributions.Count > 0;

      // Case A: Exists in Hub but NOT in TAU.
      if (hubHasRecords && !tauHasRecords)
      {
        foreach (var hubReq in hubByContract[contract.ContractNo])
        {
          var investor = hubReq.Portfolio?.Investor;
          var bankDetail = investor?.BankDetails.FirstOrDefault(bankDetail => !bankDetail.OldInd);
          var portfolioTypeName = hubReq.Portfolio?.PortfolioType?.PortfolioTypeName;

          foreach (var detail in hubReq.RecurringTradeRequestDetails)
          {
            discrepancies.Add(new DiscrepancyItem
            {
              ContractNumber = contract.ContractNo,
              InvestorId = investor?.InvestorId,
              PortfolioType = portfolioTypeName,
              HubDebitOrderDate = hubReq.DebitOrderDay,
              HubInstrumentCode = detail.Instrument?.InstrumentCode,
              HubInvestmentAmount = detail.Amount,
              HubBankName = bankDetail?.Bank?.BankName,
              HubAccountNumber = bankDetail?.AccountNo,
              HubBranchCode = bankDetail?.BranchCode,
              IsThirdPartyBankDetails = !string.IsNullOrEmpty(bankDetail?.ThirdPartyIDNo),
              HubStartDate = hubReq.StartDate,
            });
          }
        }
      }

      // Case B: Exists in TAU but NOT in Hub.
      if (tauHasRecords && !hubHasRecords)
      {
        foreach (var tauContrib in tauContributions)
        {
          // Extract instrument codes from investable selections.
          var instrumentCodes = tauContrib.InvestableChoice?.InvestableSelections?.Elements
            .Select(selection =>
            {
              var match = InstrumentCodeRegex.Match(selection.Investable?.Text ?? string.Empty);
              return match.Success ? match.Groups[1].Value : selection.Investable?.Text;
            })
            .ToList() ?? [];

          // Get TAU bank details via HATEOAS link.
          string? tauBankName = null;
          string? tauAccountNumber = null;
          string? tauBranchCode = null;

          var bankHref = tauContrib.BankAccount?.Links.FirstOrDefault()?.Href;
          if (!string.IsNullOrEmpty(bankHref))
          {
            try
            {
              var bankJson = await tauApiClient.FollowLinkAsync(bankHref, cancellationToken).ConfigureAwait(false);
              var bankDetail = JsonSerializer.Deserialize<TauBankAccountDetailResponse>(bankJson);
              tauBankName = bankDetail?.Bank?.Text;
              tauAccountNumber = bankDetail?.AccountNumber;
              var branchText = bankDetail?.Branch?.Text ?? string.Empty;
              var branchMatch = InstrumentCodeRegex.Match(branchText);
              tauBranchCode = branchMatch.Success ? branchMatch.Groups[1].Value : branchText;
            }
            catch (Exception ex)
            {
              await WriteLogAsync($"Failed to fetch TAU bank details for contract {contract.ContractNo}: {ex.Message}").ConfigureAwait(false);
            }
          }

          // Look up investor from contract.
          var investor = await investorsDb.Investors
            .FirstOrDefaultAsync(inv => inv.IDNumber == contract.IdNo, cancellationToken)
            .ConfigureAwait(false);

          // Look up portfolio type.
          var portfolio = investor != null
            ? await investorsDb.Portfolios
                .Include(port => port.PortfolioType)
                .FirstOrDefaultAsync(port => port.InvestorId == investor.InvestorId && port.ContractNumber == contract.ContractNo, cancellationToken)
                .ConfigureAwait(false)
            : null;

          var instrumentCode = instrumentCodes.Count > 0 ? string.Join(", ", instrumentCodes) : null;

          discrepancies.Add(new DiscrepancyItem
          {
            ContractNumber = contract.ContractNo,
            InvestorId = investor?.InvestorId,
            PortfolioType = portfolio?.PortfolioType?.PortfolioTypeName,
            TauDebitOrderDate = tauContrib.NextCollectionDate,
            TauInstrumentCode = instrumentCode,
            TauInvestmentAmount = tauContrib.NextCollectionAmount?.Number,
            TauBankName = tauBankName,
            TauBankAccountNumber = tauAccountNumber,
            TauBranchCode = tauBranchCode,
            TauCommencementDate = tauContrib.StartDate,
          });
        }
      }
    }

    // Check for Hub records with contracts not in TAU contract list.
    foreach (var (contractNo, hubReqs) in hubByContract)
    {
      if (processedContracts.Contains(contractNo))
      {
        continue;
      }

      foreach (var hubReq in hubReqs)
      {
        var investor = hubReq.Portfolio?.Investor;
        var bankDetail = investor?.BankDetails.FirstOrDefault(bankDetail => !bankDetail.OldInd);

        foreach (var detail in hubReq.RecurringTradeRequestDetails)
        {
          discrepancies.Add(new DiscrepancyItem
          {
            ContractNumber = contractNo,
            InvestorId = investor?.InvestorId,
            PortfolioType = hubReq.Portfolio?.PortfolioType?.PortfolioTypeName,
            HubDebitOrderDate = hubReq.DebitOrderDay,
            HubInstrumentCode = detail.Instrument?.InstrumentCode,
            HubInvestmentAmount = detail.Amount,
            HubBankName = bankDetail?.Bank?.BankName,
            HubAccountNumber = bankDetail?.AccountNo,
            HubBranchCode = bankDetail?.BranchCode,
            IsThirdPartyBankDetails = !string.IsNullOrEmpty(bankDetail?.ThirdPartyIDNo),
            HubStartDate = hubReq.StartDate,
          });
        }
      }
    }

    await WriteLogAsync($"Discrepancy check complete. Found {discrepancies.Count} mismatch(es).").ConfigureAwait(false);

    if (discrepancies.Count > 0)
    {
      // TODO: Generate Excel report and email when library is chosen.
      await WriteLogAsync("Excel report generation deferred — library not yet selected.").ConfigureAwait(false);
    }

    await MarkJobCompleteAsync(serviceProvider, JobName, DateTime.UtcNow).ConfigureAwait(false);
  }

  private static async Task<List<TauRecurringContributionItem>> GetTauRecurringContributionsAsync(
    ITauApiClient tauApiClient,
    string contractNo,
    CancellationToken cancellationToken)
  {
    var path = $"/rest/contracts/urn:tau:natural:contract:{contractNo}/recurring_contributions";
    var response = await tauApiClient.GetAsync<TauRecurringContributionList>(path, cancellationToken).ConfigureAwait(false);

    return response?.Elements?
      .Where(element => string.IsNullOrEmpty(element.EndDate))
      .ToList() ?? [];
  }

  private static async Task<List<TauContractRecord>> GetTauContractListAsync(string connectionString)
  {
    var results = new List<TauContractRecord>();

    using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync().ConfigureAwait(false);

    using var command = new SqlCommand("GetProcs.getInvestorContractList", connection)
    {
      CommandType = CommandType.StoredProcedure,
      CommandTimeout = 120,
    };

    using var reader = await command.ExecuteReaderAsync().ConfigureAwait(false);

    while (await reader.ReadAsync().ConfigureAwait(false))
    {
      results.Add(new TauContractRecord
      {
        IdNo = reader["IDNo"]?.ToString(),
        ContractNo = reader["ContractNo"]?.ToString(),
        PortfolioTypeId = reader["PortfolioTypeID"] is int pid ? pid : null,
      });
    }

    return results;
  }

  /// <summary>Represents a row from the TAU contract list stored procedure.</summary>
  private sealed class TauContractRecord
  {
    /// <summary>Gets or sets the investor ID number.</summary>
    public string? IdNo { get; set; }

    /// <summary>Gets or sets the contract number.</summary>
    public string? ContractNo { get; set; }

    /// <summary>Gets or sets the portfolio type ID.</summary>
    public int? PortfolioTypeId { get; set; }
  }
}
