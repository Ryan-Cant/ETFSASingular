namespace EtfSA.Investors.Contracts.Services;

using System.Threading.Tasks;
using EtfSA.Investors.Models.Models;
using EtfSA.Investors.Models.Queries;

/// <summary>
/// Service interface for investor command operations.
/// </summary>
public interface IInvestorCommandService
{
  /// <summary>
  /// Saves an investor (insert or update).
  /// </summary>
  /// <param name="investor">The investor to save.</param>
  /// <returns>The saved investor lookup, or null if deleted.</returns>
  Task<InvestorLookup?> SaveInvestorAsync(Investor investor);

  /// <summary>
  /// Deletes an investor by ID.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  Task DeleteInvestorAsync(int investorId);

  /// <summary>
  /// Saves a portfolio (insert or update).
  /// </summary>
  /// <param name="portfolio">The portfolio to save.</param>
  /// <returns>The saved portfolio lookup, or null if deleted.</returns>
  Task<PortfolioLookup?> SavePortfolioAsync(Portfolio portfolio);

  /// <summary>
  /// Deletes a portfolio by ID.
  /// </summary>
  /// <param name="portfolioId">The portfolio ID.</param>
  Task DeletePortfolioAsync(int portfolioId);

  /// <summary>
  /// Saves an investor bank detail (insert or update).
  /// </summary>
  /// <param name="bankDetail">The bank detail to save.</param>
  /// <returns>The saved bank detail.</returns>
  Task<InvestorBankDetail> SaveBankDetailAsync(InvestorBankDetail bankDetail);

  /// <summary>
  /// Deletes an investor bank detail by ID.
  /// </summary>
  /// <param name="bankDetailId">The bank detail ID.</param>
  Task DeleteBankDetailAsync(int bankDetailId);

  /// <summary>
  /// Saves an investor document (insert or update).
  /// </summary>
  /// <param name="document">The document to save.</param>
  /// <returns>The saved document.</returns>
  Task<InvestorDocument> SaveDocumentAsync(InvestorDocument document);

  /// <summary>
  /// Deletes an investor document by ID.
  /// </summary>
  /// <param name="documentId">The document ID.</param>
  Task DeleteDocumentAsync(int documentId);

  /// <summary>
  /// Saves an investor foreign tax record (insert or update).
  /// </summary>
  /// <param name="foreignTax">The foreign tax record to save.</param>
  /// <returns>The saved foreign tax lookup, or null if deleted.</returns>
  Task<InvestorForeignTaxLookup?> SaveForeignTaxAsync(InvestorForeignTax foreignTax);

  /// <summary>
  /// Deletes an investor foreign tax record by ID.
  /// </summary>
  /// <param name="foreignTaxId">The foreign tax ID.</param>
  Task DeleteForeignTaxAsync(int foreignTaxId);

  /// <summary>
  /// Saves an investor link (insert or update).
  /// </summary>
  /// <param name="link">The investor link to save.</param>
  /// <returns>The saved investor link lookup, or null if deleted.</returns>
  Task<InvestorLinkLookup?> SaveLinkAsync(InvestorLink link);

  /// <summary>
  /// Deletes an investor link by ID.
  /// </summary>
  /// <param name="linkId">The investor link ID.</param>
  Task DeleteLinkAsync(int linkId);

  /// <summary>
  /// Transfers user ownership from one investor to another.
  /// Migrated from cmdMoveInvestorUser stored procedure.
  /// Used when converting minors to authorized representatives.
  /// </summary>
  /// <param name="fromInvestorId">The investor ID to transfer from.</param>
  /// <param name="toInvestorId">The investor ID to transfer to.</param>
  /// <returns>A task representing the asynchronous operation.</returns>
  Task MoveInvestorUserAsync(int fromInvestorId, int toInvestorId);

  /// <summary>
  /// Saves a political sensitivity record (insert or update).
  /// </summary>
  /// <param name="politicalSensitivity">The political sensitivity record to save.</param>
  /// <returns>The saved political sensitivity lookup, or null if deleted.</returns>
  Task<PoliticalSensitivityLookup?> SavePoliticalSensitivityAsync(PoliticalSensitivity politicalSensitivity);

  /// <summary>
  /// Deletes a political sensitivity record by ID.
  /// </summary>
  /// <param name="politicalSensitivityId">The political sensitivity ID.</param>
  Task DeletePoliticalSensitivityAsync(int politicalSensitivityId);
}
