namespace EtfSA.Reporting.App.Infrastructure;

using System.Security.Claims;
using Neo.Identity;
using EtfSA.Reporting.Models;

/// <summary>
/// Maps JWT claims to a <see cref="ReportingUser"/> for the Neo Reporting framework.
/// </summary>
public class ReportingUserMapper : IUserMapper<ReportingUser>
{
  /// <inheritdoc />
  public ClaimsPrincipal? Claims { get; set; }

  /// <inheritdoc />
  public string? UserIdentifier { get; set; }

  /// <inheritdoc />
  public ReportingUser CreateNewUser() => new() { UserName = "system", EmailAddress = "system@etfsa.co.za" };

  /// <inheritdoc />
  public void UpdateUser(ReportingUser user)
  {
    // No-op: user details are managed by SecurityDbContext.
  }
}
