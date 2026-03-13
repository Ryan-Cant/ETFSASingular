namespace EtfSA.Core.App.Infrastructure;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Core.Contracts.Services;

using NeoIAuthorisationService = Neo.AuthorisationServer.Client.IAuthorisationService;
using EtfSAIAuthorisationService = EtfSA.Core.Contracts.Services.IAuthorisationService;

/// <summary>
/// Adapter that bridges the EtfSA authorisation service to Neo's
/// <see cref="NeoIAuthorisationService"/> interface, required by
/// Neo's <see cref="Neo.Model.DataAnnotations.RequireRoleAttribute"/>.
/// </summary>
public class NeoAuthorisationServiceAdapter(EtfSAIAuthorisationService etfSaAuth) : NeoIAuthorisationService
{
  /// <inheritdoc />
  public bool HasInitialized => true;

  /// <inheritdoc />
  public Task InitializeAsync() => Task.CompletedTask;

  /// <inheritdoc />
  public Task AssertUserHasRoleAsync(Enum role)
  {
    return etfSaAuth.AssertUserHasRoleAsync(role);
  }

  /// <inheritdoc />
  public Task<bool> UserHasRoleAsync(Enum role)
  {
    return etfSaAuth.UserHasRoleAsync(role);
  }

  /// <inheritdoc />
  public async Task<Dictionary<Enum, bool>> UserHasRolesAsync(IEnumerable<Enum> roles)
  {
    var results = new Dictionary<Enum, bool>();
    foreach (var role in roles)
    {
      results[role] = await etfSaAuth.UserHasRoleAsync(role).ConfigureAwait(false);
    }

    return results;
  }
}
