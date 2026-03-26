namespace EtfSA.Reporting.Api.Controllers;

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Reporting.App.Services;

/// <summary>
/// Investor-facing statement endpoint.
/// Proxies the TAU Global API detailed statement PDF.
/// Matches the VB StatementController route contract.
/// </summary>
[ApiController]
[Route("api/statement")]
[Authorize]
public class StatementQueryController(
  IStatementService statementService) : ControllerBase
{
  /// <summary>
  /// Gets a detailed statement PDF for the given investor and date range.
  /// </summary>
  [HttpGet]
  public async Task<IActionResult> GetStatement(
    [FromQuery] int investorId,
    [FromQuery] int portfolioTypeId,
    [FromQuery] DateTime startDate,
    [FromQuery] DateTime endDate,
    [FromServices] CancellationToken cancellationToken)
  {
    var (pdfBytes, fileName) = await statementService.GetDetailedStatementAsync(
      investorId, portfolioTypeId, startDate, endDate, cancellationToken)
      .ConfigureAwait(false);

    return File(pdfBytes, System.Net.Mime.MediaTypeNames.Application.Pdf, fileName);
  }
}
