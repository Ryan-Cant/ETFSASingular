namespace EtfSA.Core.App.Infrastructure;

using System;
using System.Security.Claims;
using Neo.Identity;
using EtfSA.Core.Models.Models;

/// <summary>
/// Maps JWT claims to a <see cref="CoreUser"/> for Neo's user resolver framework.
/// </summary>
public class CoreUserMapper : IUserMapper<CoreUser>
{
  /// <inheritdoc />
  public ClaimsPrincipal? Claims { get; set; }

  /// <inheritdoc />
  public string? UserIdentifier { get; set; }

  /// <inheritdoc />
  public CoreUser CreateNewUser() => new()
  {
    UserId = int.TryParse(UserIdentifier, out var id) ? id : 0,
    Guid = Guid.TryParse(UserIdentifier, out var guid) ? guid : Guid.Empty,
    UserName = Claims?.Identity?.Name ?? "system",
    EmailAddress = "system@etfsa.co.za",
  };

  /// <inheritdoc />
  public void UpdateUser(CoreUser user)
  {
    // No-op: user details are managed by SecurityDbContext.
  }
}
