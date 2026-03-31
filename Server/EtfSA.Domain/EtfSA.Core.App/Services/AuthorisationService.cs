namespace EtfSA.Core.App.Services;

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using EtfSA.Core.Contracts.Services;

/// <summary>
/// Implementation of the authorization service.
/// </summary>
public class AuthorisationService(
  IHttpContextAccessor httpContextAccessor
) : IAuthorisationService
{
  private readonly IHttpContextAccessor httpContextAccessor = httpContextAccessor;

  /// <inheritdoc/>
  public Task AssertUserHasRoleAsync(object role)
  {
    var roleName = role.ToString() ?? string.Empty;

    if (!(this.httpContextAccessor.HttpContext?.User?.IsInRole(roleName) ?? false))
    {
      throw new UnauthorizedAccessException($"User does not have the required role: {roleName}");
    }

    return Task.CompletedTask;
  }

  /// <inheritdoc/>
  public Task<bool> UserHasRoleAsync(object role)
  {
    var roleName = role.ToString() ?? string.Empty;
    return Task.FromResult(this.httpContextAccessor.HttpContext?.User?.IsInRole(roleName) ?? false);
  }
}
