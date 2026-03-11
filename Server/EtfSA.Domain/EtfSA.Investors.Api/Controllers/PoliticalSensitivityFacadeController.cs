namespace EtfSA.Investors.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Investors.Contracts.Services;
using EtfSA.Investors.Models.Models;
using EtfSA.Investors.Models.Queries;

/// <summary>
/// Investor-facing endpoint for political sensitivity data.
/// </summary>
[Route("api/political-sensitivity")]
[ApiController]
[Authorize]
public class PoliticalSensitivityFacadeController(
  IInvestorQueryService investorQueryService,
  IInvestorCommandService investorCommandService
) : ControllerBase
{
  private readonly IInvestorQueryService investorQueryService = investorQueryService;
  private readonly IInvestorCommandService investorCommandService = investorCommandService;

  /// <summary>
  /// Gets political sensitivities for an investor.
  /// </summary>
  /// <param name="investorId">The investor ID.</param>
  /// <returns>The political sensitivity list.</returns>
  [HttpGet]
  public Task<IReadOnlyList<PoliticalSensitivityLookup>> GetInvestorPoliticalSensitivity([FromQuery] int investorId)
    => this.investorQueryService.GetPoliticalSensitivitiesForInvestorAsync(investorId);

  /// <summary>
  /// Saves a political sensitivity record.
  /// </summary>
  /// <param name="entity">The political sensitivity to save.</param>
  /// <returns>The saved political sensitivity lookup.</returns>
  [HttpPost]
  public Task<PoliticalSensitivityLookup?> SaveInvestorPoliticalSensitivity([FromBody] PoliticalSensitivity entity)
    => this.investorCommandService.SavePoliticalSensitivityAsync(entity);
}
