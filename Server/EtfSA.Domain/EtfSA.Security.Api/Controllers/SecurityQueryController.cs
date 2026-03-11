namespace EtfSA.Security.Api.Controllers;

using System;
using System.Security.Claims;
using System.Threading.Tasks;
using EtfSA.Security.Contracts.Services;
using EtfSA.Security.Models.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Handles authentication read operations.
/// </summary>
[Route("api/security")]
[ApiController]
[Authorize]
public class SecurityQueryController(IAuthenticationQueryService authenticationQueryService) : ControllerBase
{
  private readonly IAuthenticationQueryService authenticationQueryService = authenticationQueryService;

  /// <summary>Generates a fresh JWT token for the currently authenticated user.</summary>
  [HttpPost("refresh-token-info")]
  public async Task<ActionResult<TokenInfoDto>> RefreshTokenInfo()
  {
    var userId = GetCurrentUserId();
    var result = await this.authenticationQueryService.RefreshTokenInfoAsync(userId);
    return Ok(result);
  }

  private int GetCurrentUserId()
  {
    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (!int.TryParse(userIdClaim, out var userId) || userId <= 0)
    {
      throw new UnauthorizedAccessException("Invalid user identity.");
    }

    return userId;
  }
}
