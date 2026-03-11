namespace EtfSA.Investors.Api.Controllers;

using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Investors.Contracts.Dtos.CallCentre;
using EtfSA.Investors.Contracts.Services;

/// <summary>
/// Call centre command endpoints for admin operations.
/// </summary>
[ApiController]
[Route("api/call-centre")]
[Authorize]
public class CallCentreCommandController(
  ICallCentreCommandService callCentreCommandService) : ControllerBase
{
  /// <summary>
  /// Creates or updates a user comment.
  /// </summary>
  [HttpPost("comment")]
  public async Task<ActionResult<UserCommentDto>> SaveComment([FromBody] SaveUserCommentRequest request)
  {
    var result = await callCentreCommandService.SaveUserCommentAsync(request)
      .ConfigureAwait(false);
    return Ok(result);
  }

  /// <summary>
  /// Deletes a user comment.
  /// </summary>
  [HttpDelete("comment/{id}")]
  public async Task<IActionResult> DeleteComment(int id)
  {
    await callCentreCommandService.DeleteUserCommentAsync(id)
      .ConfigureAwait(false);
    return NoContent();
  }

  /// <summary>
  /// Authorises or rejects a pending investor change.
  /// Enforces dual-control — the authorising user must differ from the change creator.
  /// </summary>
  [HttpPost("authorise-change")]
  public async Task<IActionResult> AuthoriseChange([FromBody] AuthoriseRejectRequest request)
  {
    await callCentreCommandService.AuthoriseInvestorChangeAsync(request)
      .ConfigureAwait(false);
    return Ok();
  }

  /// <summary>
  /// Authorises or rejects a document.
  /// Enforces dual-control — the authorising user must differ from the document uploader.
  /// </summary>
  [HttpPost("authorise-document")]
  public async Task<IActionResult> AuthoriseDocument([FromBody] AuthoriseRejectRequest request)
  {
    await callCentreCommandService.AuthoriseDocumentAsync(request)
      .ConfigureAwait(false);
    return Ok();
  }

  /// <summary>
  /// Authorises or rejects a banking document.
  /// Enforces dual-control. On approval, stamps BankDetailAuthorisedDate.
  /// </summary>
  [HttpPost("authorise-banking")]
  public async Task<IActionResult> AuthoriseBanking([FromBody] AuthoriseRejectRequest request)
  {
    await callCentreCommandService.AuthoriseBankingDocumentAsync(request)
      .ConfigureAwait(false);
    return Ok();
  }
}
