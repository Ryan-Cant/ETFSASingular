namespace EtfSA.Core.App.Services;

using System;
using System.Threading.Tasks;
using EtfSA.Core.Contracts.Services;
using EtfSA.Core.Models.Infrastructure;

/// <summary>
/// Implementation of the authorization service.
/// </summary>
public class AuthorisationService(
  ICurrentUserService currentUserService
) : IAuthorisationService
{
  private readonly ICurrentUserService currentUserService = currentUserService;

  /// <inheritdoc/>
  public Task AssertUserHasRoleAsync(object role)
  {
    var roleName = role.ToString() ?? string.Empty;

    if (!this.currentUserService.HasRole(roleName))
    {
      throw new UnauthorizedAccessException($"User does not have the required role: {roleName}");
    }

    return Task.CompletedTask;
  }

  /// <inheritdoc/>
  public Task<bool> UserHasRoleAsync(object role)
  {
    var roleName = role.ToString() ?? string.Empty;
    return Task.FromResult(this.currentUserService.HasRole(roleName));
  }

  /// <inheritdoc/>
  public int GetCurrentUserId()
  {
    return this.currentUserService.GetCurrentUserId();
  }
}
