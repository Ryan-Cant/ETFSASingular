namespace EtfSA.Investors.Api.Controllers;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models.Models;

/// <summary>
/// Investor-facing endpoint for investor document queries.
/// </summary>
[Route("api/investor-document")]
[ApiController]
[Authorize]
public class InvestorDocumentFacadeController(
  IInvestorQueryService investorQueryService
) : ControllerBase
{
  /// <summary>Document type ID for tax certificates.</summary>
  private const int TaxCertificateDocumentTypeId = 13;

  private readonly IInvestorQueryService investorQueryService = investorQueryService;

  /// <summary>
  /// Gets tax certificate documents for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The list of tax certificate documents.</returns>
  [HttpGet("tax-certificates")]
  public async Task<ActionResult<List<InvestorDocument>>> GetTaxCertificates([FromQuery] int investorId)
  {
    var documents = await this.investorQueryService.GetDocumentsForInvestorAsync(investorId).ConfigureAwait(false);

    var taxCertificates = documents
      .Where(document => document.DocumentTypeId == TaxCertificateDocumentTypeId)
      .ToList();

    return Ok(taxCertificates);
  }
}
