namespace EtfSA.Reporting.App.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Reporting.Contracts.Services;

/// <summary>
/// Retrieves detailed statement PDFs from the TAU Global API.
/// Matches the VB InvestorIntegration.GetDetailedStatementForInvestorFromGlobal flow.
/// </summary>
public class StatementService(
  ITauApiClient tauApiClient,
  IInvestorQueryService investorQueryService,
  ILogger<StatementService> logger) : IStatementService
{
  private static readonly Dictionary<string, string> PortfolioTypeNames = new(StringComparer.OrdinalIgnoreCase)
  {
    { "Discretionary", "Normal" },
    { "Tax Free", "TaxFree" },
    { "Retirement Annuity", "RetirementAnnuity" },
  };

  public async Task<(byte[] PdfBytes, string FileName)> GetDetailedStatementAsync(
    int investorId,
    int portfolioTypeId,
    DateTime startDate,
    DateTime endDate,
    CancellationToken cancellationToken = default)
  {
    // Look up the investor's portfolio to get the TAU contract OID.
    var portfolios = await investorQueryService.GetPortfoliosForInvestorAsync(investorId)
      .ConfigureAwait(false);

    var portfolio = portfolios.FirstOrDefault(portfolioLookup => portfolioLookup.PortfolioTypeId == portfolioTypeId);
    if (portfolio == null)
    {
      throw new InvalidOperationException(
        $"No portfolio found for investor {investorId} with portfolio type {portfolioTypeId}.");
    }

    if (string.IsNullOrWhiteSpace(portfolio.ContractNumber))
    {
      throw new InvalidOperationException(
        $"Portfolio {portfolio.PortfolioId} does not have a TAU contract number.");
    }

    // Resolve the TAU contract ID (OID) from the contract number if not cached.
    string contractId = portfolio.TauContractOid ?? string.Empty;
    if (string.IsNullOrWhiteSpace(contractId))
    {
      // Fetch the contract summary from TAU to get the persistent OID.
      string contractUrn = $"urn:tau:natural:contract:{portfolio.ContractNumber}";
      string contractPath = $"/rest/contracts/{Uri.EscapeDataString(contractUrn)}";

      try
      {
        var summary = await tauApiClient.GetAsync<TauContractSummaryResponse>(contractPath, cancellationToken)
          .ConfigureAwait(false);
        contractId = summary?.Id ?? string.Empty;
      }
      catch (Exception ex)
      {
        logger.LogError(ex, "Failed to resolve TAU contract ID for contract number {ContractNumber}", portfolio.ContractNumber);
        throw;
      }
    }

    if (string.IsNullOrWhiteSpace(contractId))
    {
      throw new InvalidOperationException(
        $"Could not resolve TAU contract ID for contract number {portfolio.ContractNumber}.");
    }

    // Fetch the detailed statement PDF from TAU.
    string start = startDate.ToString("yyyy-MM-dd");
    string end = endDate.ToString("yyyy-MM-dd");
    string statementPath =
      $"/rest/contracts/contract_detailed_statement_pdf/" +
      $"?contract_id=urn:tau:persistent:{contractId}:0" +
      $"&start_date={start}" +
      $"&end_date={end}" +
      $"&password_protect=false";

    byte[] pdfBytes = await tauApiClient.GetBytesAsync(statementPath, cancellationToken)
      .ConfigureAwait(false);

    // Build the file name based on portfolio type.
    string typeName = portfolio.PortfolioTypeName ?? "Statement";
    if (PortfolioTypeNames.TryGetValue(typeName, out string? mappedName))
    {
      typeName = mappedName;
    }

    string fileName = $"{typeName}_Statement_{start}_{end}.pdf";

    return (pdfBytes, fileName);
  }

  /// <summary>
  /// Minimal DTO to extract the contract ID from a TAU contract summary response.
  /// </summary>
  private class TauContractSummaryResponse
  {
    public string? Id { get; set; }
  }
}
