namespace EtfSA.Reporting.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Reporting.Contracts.Dtos;
using EtfSA.Reporting.Contracts.Services;

/// <summary>
/// Investor-facing reporting endpoints.
/// Matches the VB ReportingController route contract.
/// </summary>
[ApiController]
[Route("api/reporting")]
[Authorize]
public class ReportingFacadeController(
  IDistributionQueryService distributionQueryService) : ControllerBase
{
  /// <summary>
  /// Gets the distribution list for an investor by portfolio type.
  /// </summary>
  [HttpGet("distributions/{portfolioType}/{investorId}")]
  public async Task<ActionResult<List<DistributionDto>>> GetDistributions(
    [FromRoute] int portfolioType,
    [FromRoute] int investorId)
  {
    var result = await distributionQueryService.GetDistributionsAsync(portfolioType, investorId)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Distribution report export (Excel).
  /// Now served via Neo Reporting framework at api/reporting/excel/Distribution.
  /// </summary>
  [HttpGet("distribution-report")]
  public IActionResult GetDistributionReport(
    [FromQuery] int investorId,
    [FromQuery] int portfolioTypeId,
    [FromQuery] string? startDate,
    [FromQuery] string? endDate)
  {
    return RedirectPermanent("/api/reporting");
  }
}
