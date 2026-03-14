namespace EtfSA.Investors.Api.Controllers;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Investors.Contracts.Dtos.CallCentre;
using EtfSA.Investors.Contracts.Services;

/// <summary>
/// Call centre query endpoints for admin operations.
/// </summary>
[ApiController]
[Route("api/call-centre")]
[Authorize]
public class CallCentreQueryController(
  ICallCentreQueryService callCentreQueryService) : ControllerBase
{
  /// <summary>
  /// Gets user comments for an investor.
  /// </summary>
  [HttpGet("comments/{investorId}")]
  public async Task<ActionResult<List<UserCommentDto>>> GetComments(
    [FromRoute] int investorId,
    [FromQuery] DateTime? startDate = null,
    [FromQuery] DateTime? endDate = null)
  {
    var result = await callCentreQueryService.GetUserCommentsForInvestorAsync(investorId, startDate, endDate)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Searches investors by name, ID number, or email.
  /// </summary>
  [HttpGet("investors/search")]
  public async Task<ActionResult<List<InvestorSearchResultDto>>> SearchInvestors(
    [FromQuery] string term)
  {
    var result = await callCentreQueryService.SearchInvestorsAsync(term)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Gets all pending investor change requests.
  /// </summary>
  [HttpGet("pending-changes")]
  public async Task<ActionResult<List<InvestorHistoryDto>>> GetPendingChanges()
  {
    var result = await callCentreQueryService.GetPendingInvestorChangesAsync()
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Gets the field-by-field diff for a specific pending change.
  /// </summary>
  [HttpGet("change-details/{investorHistoryId}")]
  public async Task<ActionResult<List<InvestorChangeDetailDto>>> GetChangeDetails([FromRoute] int investorHistoryId)
  {
    var result = await callCentreQueryService.GetInvestorChangeDetailsAsync(investorHistoryId)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Gets non-banking documents pending authorisation.
  /// </summary>
  [HttpGet("pending-documents")]
  public async Task<ActionResult<List<DocumentAuthorisationDto>>> GetPendingDocuments()
  {
    var result = await callCentreQueryService.GetPendingDocumentAuthorisationsAsync()
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Gets banking documents pending authorisation.
  /// </summary>
  [HttpGet("pending-banking")]
  public async Task<ActionResult<List<BankingDocAuthorisationDto>>> GetPendingBanking()
  {
    var result = await callCentreQueryService.GetPendingBankingAuthorisationsAsync()
      .ConfigureAwait(false);
    return Ok(result);
  }
}
