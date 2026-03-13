namespace EtfSA.Integrations.Api.Controllers;

using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EtfSA.Core.Models.Infrastructure;
using Neo.Model.DataAnnotations;
using EtfSA.Integrations.App;
using EtfSA.Integrations.Contracts.Services;
using EtfSA.Integrations.Models.Queries;

/// <summary>
/// Controller for Integrations query operations.
/// </summary>
/// <param name="integrationsQueryService">The integrations query service.</param>
[Route("api/integrations")]
[ApiController]
public class IntegrationsQueryController(
  IIntegrationsQueryService integrationsQueryService
) : ControllerBase
{
  private readonly IIntegrationsQueryService integrationsQueryService = integrationsQueryService;

  /// <summary>
  /// Gets Hyphen verification records for an investor bank detail.
  /// </summary>
  /// <param name="investorBankDetailId">The investor bank detail ID.</param>
  /// <returns>The Hyphen verification lookups.</returns>
  [HttpGet("hyphen-verification/by-bank-detail/{investorBankDetailId}")]
  [RequireRole(IntegrationsRoles.HyphenVerifications.View)]
  public Task<IReadOnlyList<HyphenVerificationLookup>> GetHyphenVerificationsForBankDetail(
    int investorBankDetailId)
  {
    return this.integrationsQueryService.GetHyphenVerificationsForBankDetailAsync(
      investorBankDetailId);
  }

  /// <summary>
  /// Gets Hyphen verification records matching the criteria.
  /// </summary>
  /// <param name="criteria">The filter criteria.</param>
  /// <returns>The Hyphen verification lookups.</returns>
  [HttpPost("hyphen-verification/search")]
  [RequireRole(IntegrationsRoles.HyphenVerifications.View)]
  public Task<IReadOnlyList<HyphenVerificationLookup>> SearchHyphenVerifications(
    [FromBody] HyphenVerificationCriteria criteria)
  {
    return this.integrationsQueryService.GetHyphenVerificationsAsync(criteria);
  }

  /// <summary>
  /// Gets a paged list of Global API log entries.
  /// </summary>
  /// <param name="pageNumber">The page number.</param>
  /// <param name="pageSize">The page size.</param>
  /// <returns>The paged result of Global API log lookups.</returns>
  [HttpPost("global-api-log/lookup/paged")]
  [RequireRole(IntegrationsRoles.GlobalApiLogs.View)]
  public Task<PageResult<GlobalApiLogLookup>> GetGlobalApiLogsPaged(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 20)
  {
    PageRequest pageRequest = new() { PageNumber = pageNumber, PageSize = pageSize };
    return this.integrationsQueryService.GetGlobalApiLogsPagedAsync(pageRequest);
  }
}
