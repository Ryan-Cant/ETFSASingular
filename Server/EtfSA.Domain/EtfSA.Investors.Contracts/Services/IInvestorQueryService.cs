namespace EtfSA.Investors.Contracts.Services;

using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Investors.Models.Models;
using EtfSA.Investors.Models.Queries;

/// <summary>
/// Service interface for investor query operations.
/// </summary>
public interface IInvestorQueryService
{
  /// <summary>
  /// Gets an investor by ID.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The investor, or null if not found.</returns>
  Task<Investor?> GetInvestorAsync(int investorId);

  /// <summary>
  /// Gets an investor by ID number.
  /// </summary>
  /// <param name="idNumber">The ID number.</param>
  /// <returns>The investor, or null if not found.</returns>
  Task<Investor?> GetInvestorByIdNumberAsync(string idNumber);

  /// <summary>
  /// Gets an investor by external registration ID (KYCDD ClientID).
  /// </summary>
  /// <param name="externalRegistrationId">The external registration ID.</param>
  /// <returns>The investor, or null if not found.</returns>
  Task<Investor?> GetInvestorByExternalRegistrationIdAsync(string externalRegistrationId);

  /// <summary>
  /// Gets investors matching the criteria.
  /// </summary>
  /// <param name="criteria">The filter criteria.</param>
  /// <returns>The matching investor lookups.</returns>
  Task<List<InvestorLookup>> GetInvestorsAsync(InvestorCriteria criteria);

  /// <summary>
  /// Gets a paged list of investors matching the criteria.
  /// </summary>
  /// <param name="criteria">The filter criteria.</param>
  /// <param name="pageRequest">The page request.</param>
  /// <returns>The paged result of investor lookups.</returns>
  Task<PageResult<InvestorLookup>> GetInvestorsPagedAsync(
    InvestorCriteria criteria,
    PageRequest pageRequest);

  /// <summary>
  /// Gets a portfolio by ID.
  /// </summary>
  /// <param name="portfolioId">The portfolio ID.</param>
  /// <returns>The portfolio, or null if not found.</returns>
  Task<Portfolio?> GetPortfolioAsync(int portfolioId);

  /// <summary>
  /// Gets portfolios for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The portfolio lookups.</returns>
  Task<List<PortfolioLookup>> GetPortfoliosForInvestorAsync(int investorId);

  /// <summary>
  /// Gets portfolios matching the criteria.
  /// </summary>
  /// <param name="criteria">The filter criteria.</param>
  /// <returns>The matching portfolio lookups.</returns>
  Task<List<PortfolioLookup>> GetPortfoliosAsync(PortfolioCriteria criteria);

  /// <summary>
  /// Gets bank details for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The bank details.</returns>
  Task<List<InvestorBankDetail>> GetBankDetailsForInvestorAsync(int investorId);

  /// <summary>
  /// Gets documents for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The documents.</returns>
  Task<List<InvestorDocument>> GetDocumentsForInvestorAsync(int investorId);

  /// <summary>
  /// Gets the latest investor document for a given document type.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <param name="documentTypeId">The document type ID.</param>
  /// <returns>The latest investor document, or null if none found.</returns>
  Task<InvestorDocument?> GetLatestInvestorDocumentByTypeAsync(int investorId, int documentTypeId);

  /// <summary>
  /// Gets an investor document by its linked document ID.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <param name="documentId">The document ID (FK to Document table).</param>
  /// <returns>The investor document, or null if not found.</returns>
  Task<InvestorDocument?> GetInvestorDocumentByDocumentIdAsync(int investorId, int documentId);

  /// <summary>
  /// Gets foreign tax records for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The foreign tax lookups.</returns>
  Task<List<InvestorForeignTaxLookup>> GetForeignTaxesForInvestorAsync(int investorId);

  /// <summary>
  /// Gets history records for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The investor history lookups.</returns>
  Task<List<InvestorHistoryLookup>> GetHistoryForInvestorAsync(int investorId);

  /// <summary>
  /// Gets a paged list of investor history records matching the criteria.
  /// </summary>
  /// <param name="criteria">The filter criteria.</param>
  /// <param name="pageRequest">The page request.</param>
  /// <returns>The paged result of investor history lookups.</returns>
  Task<PageResult<InvestorHistoryLookup>> GetHistoryPagedAsync(
    InvestorHistoryCriteria criteria,
    PageRequest pageRequest);

  /// <summary>
  /// Gets links for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The investor link lookups.</returns>
  Task<List<InvestorLinkLookup>> GetLinksForInvestorAsync(int investorId);

  /// <summary>
  /// Gets status history for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The investor status history lookups.</returns>
  Task<List<InvestorStatusHistoryLookup>> GetStatusHistoryForInvestorAsync(int investorId);

  /// <summary>
  /// Gets political sensitivity records for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The political sensitivity lookups.</returns>
  Task<IReadOnlyList<PoliticalSensitivityLookup>> GetPoliticalSensitivitiesForInvestorAsync(int investorId);

  /// <summary>
  /// Checks for duplicate investors by email, ID number, or username.
  /// Migrated from cmdCheckForDuplicates stored procedure.
  /// </summary>
  /// <param name="email">The email address to check.</param>
  /// <param name="idNo">The ID number to check.</param>
  /// <param name="userName">The username to check.</param>
  /// <param name="excludeInvestorId">Optional investor ID to exclude from the check.</param>
  /// <returns>The duplicate check result.</returns>
  Task<DuplicateCheckResult> CheckForDuplicatesAsync(
    string? email,
    string? idNo,
    string? userName,
    int? excludeInvestorId = null);
}

/// <summary>
/// Result of a duplicate check operation.
/// </summary>
public class DuplicateCheckResult
{
  /// <summary>
  /// Gets or sets a value indicating whether a duplicate was found.
  /// </summary>
  public bool DuplicateFound { get; set; }

  /// <summary>
  /// Gets or sets the type of duplicate found (Email, IDNo, UserName, or null).
  /// </summary>
  public string? DuplicateType { get; set; }

  /// <summary>
  /// Gets or sets the investor ID of the duplicate.
  /// </summary>
  public int? DuplicateInvestorId { get; set; }

  /// <summary>
  /// Gets or sets the full name of the duplicate investor.
  /// </summary>
  public string? DuplicateFullName { get; set; }
}
