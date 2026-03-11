namespace EtfSA.Core.App.Services;

using System.Security.Claims;
using EtfSA.Core.Models.Infrastructure;
using Microsoft.AspNetCore.Http;

/// <summary>
/// Service for accessing the current user from HttpContext.
/// </summary>
public class CurrentUserService(
  IHttpContextAccessor httpContextAccessor
) : ICurrentUserService
{
  private readonly IHttpContextAccessor httpContextAccessor = httpContextAccessor;

  /// <inheritdoc/>
  public int GetCurrentUserId()
  {
    var userIdClaim = this.httpContextAccessor.HttpContext?.User?
      .FindFirst(ClaimTypes.NameIdentifier)?.Value;

    return int.TryParse(userIdClaim, out var userId) ? userId : 0;
  }

  /// <inheritdoc/>
  public string? GetCurrentUserName()
  {
    return this.httpContextAccessor.HttpContext?.User?.Identity?.Name;
  }

  /// <inheritdoc/>
  public bool HasRole(string role)
  {
    return this.httpContextAccessor.HttpContext?.User?.IsInRole(role) ?? false;
  }
}
