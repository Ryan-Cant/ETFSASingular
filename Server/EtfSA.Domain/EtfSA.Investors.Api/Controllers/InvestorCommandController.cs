namespace EtfSA.Investors.Api.Controllers;

using System.Threading.Tasks;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Investors.App;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models.Models;
using EtfSA.Investors.Models.Queries;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Controller for investor command operations.
/// </summary>
[Route("api/investor")]
[ApiController]
public class InvestorCommandController(
  IInvestorCommandService investorCommandService,
  IFicaService ficaService
) : ControllerBase
{
  private readonly IInvestorCommandService investorCommandService = investorCommandService;
  private readonly IFicaService ficaService = ficaService;

  /// <summary>
  /// Saves an investor (insert or update).
  /// </summary>
  /// <param name="investor">The investor to save.</param>
  /// <returns>The saved investor lookup.</returns>
  [HttpPost]
  [RequireRole(InvestorsRoles.Investors.Edit)]
  public Task<InvestorLookup?> SaveInvestor([FromBody] Investor investor)
  {
    return this.investorCommandService.SaveInvestorAsync(investor);
  }

  /// <summary>
  /// Deletes an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  [HttpDelete("{investorId}")]
  [RequireRole(InvestorsRoles.Investors.Delete)]
  public Task DeleteInvestor(int investorId)
  {
    return this.investorCommandService.DeleteInvestorAsync(investorId);
  }

  /// <summary>
  /// Saves a portfolio (insert or update).
  /// </summary>
  /// <param name="portfolio">The portfolio to save.</param>
  /// <returns>The saved portfolio lookup.</returns>
  [HttpPost("portfolio")]
  [RequireRole(InvestorsRoles.Portfolios.Edit)]
  public Task<PortfolioLookup?> SavePortfolio([FromBody] Portfolio portfolio)
  {
    return this.investorCommandService.SavePortfolioAsync(portfolio);
  }

  /// <summary>
  /// Deletes a portfolio.
  /// </summary>
  /// <param name="portfolioId">The portfolio ID.</param>
  [HttpDelete("portfolio/{portfolioId}")]
  [RequireRole(InvestorsRoles.Portfolios.Delete)]
  public Task DeletePortfolio(int portfolioId)
  {
    return this.investorCommandService.DeletePortfolioAsync(portfolioId);
  }

  /// <summary>
  /// Saves an investor bank detail (insert or update).
  /// </summary>
  /// <param name="bankDetail">The bank detail to save.</param>
  /// <returns>The saved bank detail.</returns>
  [HttpPost("bank-detail")]
  [RequireRole(InvestorsRoles.BankDetails.Edit)]
  public Task<InvestorBankDetail> SaveBankDetail([FromBody] InvestorBankDetail bankDetail)
  {
    return this.investorCommandService.SaveBankDetailAsync(bankDetail);
  }

  /// <summary>
  /// Deletes an investor bank detail.
  /// </summary>
  /// <param name="bankDetailId">The bank detail ID.</param>
  [HttpDelete("bank-detail/{bankDetailId}")]
  [RequireRole(InvestorsRoles.BankDetails.Delete)]
  public Task DeleteBankDetail(int bankDetailId)
  {
    return this.investorCommandService.DeleteBankDetailAsync(bankDetailId);
  }

  /// <summary>
  /// Saves an investor document (insert or update).
  /// </summary>
  /// <param name="document">The document to save.</param>
  /// <returns>The saved document.</returns>
  [HttpPost("document")]
  [RequireRole(InvestorsRoles.Documents.Edit)]
  public Task<InvestorDocument> SaveDocument([FromBody] InvestorDocument document)
  {
    return this.investorCommandService.SaveDocumentAsync(document);
  }

  /// <summary>
  /// Deletes an investor document.
  /// </summary>
  /// <param name="documentId">The document ID.</param>
  [HttpDelete("document/{documentId}")]
  [RequireRole(InvestorsRoles.Documents.Delete)]
  public Task DeleteDocument(int documentId)
  {
    return this.investorCommandService.DeleteDocumentAsync(documentId);
  }

  /// <summary>
  /// Saves an investor foreign tax record (insert or update).
  /// </summary>
  /// <param name="foreignTax">The foreign tax record to save.</param>
  /// <returns>The saved foreign tax lookup, or null if deleted.</returns>
  [HttpPost("foreign-tax")]
  [RequireRole(InvestorsRoles.ForeignTax.Edit)]
  public Task<InvestorForeignTaxLookup?> SaveForeignTax([FromBody] InvestorForeignTax foreignTax)
  {
    return this.investorCommandService.SaveForeignTaxAsync(foreignTax);
  }

  /// <summary>
  /// Deletes an investor foreign tax record.
  /// </summary>
  /// <param name="foreignTaxId">The foreign tax ID.</param>
  [HttpDelete("foreign-tax/{foreignTaxId}")]
  [RequireRole(InvestorsRoles.ForeignTax.Delete)]
  public Task DeleteForeignTax(int foreignTaxId)
  {
    return this.investorCommandService.DeleteForeignTaxAsync(foreignTaxId);
  }

  /// <summary>
  /// Saves an investor link (insert or update).
  /// </summary>
  /// <param name="link">The investor link to save.</param>
  /// <returns>The saved investor link lookup, or null if deleted.</returns>
  [HttpPost("link")]
  [RequireRole(InvestorsRoles.Links.Edit)]
  public Task<InvestorLinkLookup?> SaveLink([FromBody] InvestorLink link)
  {
    return this.investorCommandService.SaveLinkAsync(link);
  }

  /// <summary>
  /// Deletes an investor link.
  /// </summary>
  /// <param name="linkId">The investor link ID.</param>
  [HttpDelete("link/{linkId}")]
  [RequireRole(InvestorsRoles.Links.Delete)]
  public Task DeleteLink(int linkId)
  {
    return this.investorCommandService.DeleteLinkAsync(linkId);
  }

  /// <summary>
  /// Updates the FICA status for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <param name="ficaStatusIdIdentity">The FICA status ID for identity.</param>
  /// <param name="ficaStatusIdAddress">The FICA status ID for address.</param>
  /// <param name="ficaStatusIdTaxNumber">The FICA status ID for tax number.</param>
  [HttpPost("{investorId}/update-fica-status")]
  [RequireRole(InvestorsRoles.Investors.Edit)]
  public Task UpdateFicaStatus(
    int investorId,
    [FromQuery] int ficaStatusIdIdentity,
    [FromQuery] int ficaStatusIdAddress,
    [FromQuery] int ficaStatusIdTaxNumber)
  {
    return this.ficaService.UpdateFicaStatusAsync(
      investorId,
      ficaStatusIdIdentity,
      ficaStatusIdAddress,
      ficaStatusIdTaxNumber);
  }

  /// <summary>
  /// Transfers user ownership from one investor to another.
  /// </summary>
  /// <param name="fromInvestorId">The investor ID to transfer from.</param>
  /// <param name="toInvestorId">The investor ID to transfer to.</param>
  [HttpPost("move-user")]
  [RequireRole(InvestorsRoles.Investors.Edit)]
  public Task MoveInvestorUser(
    [FromQuery] int fromInvestorId,
    [FromQuery] int toInvestorId)
  {
    return this.investorCommandService.MoveInvestorUserAsync(fromInvestorId, toInvestorId);
  }

  /// <summary>
  /// Saves a political sensitivity record (insert or update).
  /// </summary>
  /// <param name="politicalSensitivity">The political sensitivity record to save.</param>
  /// <returns>The saved political sensitivity lookup.</returns>
  [HttpPost("political-sensitivity")]
  [RequireRole(InvestorsRoles.PoliticalSensitivities.Edit)]
  public Task<PoliticalSensitivityLookup?> SavePoliticalSensitivity(
    [FromBody] PoliticalSensitivity politicalSensitivity)
  {
    return this.investorCommandService.SavePoliticalSensitivityAsync(politicalSensitivity);
  }

  /// <summary>
  /// Deletes a political sensitivity record.
  /// </summary>
  /// <param name="politicalSensitivityId">The political sensitivity ID.</param>
  [HttpDelete("political-sensitivity/{politicalSensitivityId}")]
  [RequireRole(InvestorsRoles.PoliticalSensitivities.Delete)]
  public Task DeletePoliticalSensitivity(int politicalSensitivityId)
  {
    return this.investorCommandService.DeletePoliticalSensitivityAsync(politicalSensitivityId);
  }
}
