namespace EtfSA.Integrations.Api.Controllers;

using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Integrations.App;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Integrations.Models.Models;
using EtfSA.Integrations.Models.Queries;

/// <summary>
/// Controller for Integrations command operations.
/// </summary>
/// <param name="integrationsCommandService">The integrations command service.</param>
[Route("api/integrations")]
[ApiController]
public class IntegrationsCommandController(
  IIntegrationsCommandService integrationsCommandService
) : ControllerBase
{
  private readonly IIntegrationsCommandService integrationsCommandService = integrationsCommandService;

  /// <summary>
  /// Saves a Hyphen verification record (insert or update).
  /// </summary>
  /// <param name="hyphenVerification">The Hyphen verification record to save.</param>
  /// <returns>The saved Hyphen verification lookup.</returns>
  [HttpPost("hyphen-verification")]
  [RequireRole(IntegrationsRoles.HyphenVerifications.Edit)]
  public Task<HyphenVerificationLookup?> SaveHyphenVerification(
    [FromBody] HyphenVerification hyphenVerification)
  {
    return this.integrationsCommandService.SaveHyphenVerificationAsync(hyphenVerification);
  }

  /// <summary>
  /// Deletes a Hyphen verification record.
  /// </summary>
  /// <param name="hyphenVerificationId">The Hyphen verification ID.</param>
  [HttpDelete("hyphen-verification/{hyphenVerificationId}")]
  [RequireRole(IntegrationsRoles.HyphenVerifications.Delete)]
  public Task DeleteHyphenVerification(int hyphenVerificationId)
  {
    return this.integrationsCommandService.DeleteHyphenVerificationAsync(hyphenVerificationId);
  }
}
