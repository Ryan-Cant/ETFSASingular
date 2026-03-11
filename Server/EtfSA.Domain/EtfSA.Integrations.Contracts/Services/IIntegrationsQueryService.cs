namespace EtfSA.Integrations.Contracts.Services;

using System.Collections.Generic;
using System.Threading.Tasks;
using EtfSA.Core.Models.Infrastructure;
using EtfSA.Integrations.Models.Queries;

/// <summary>
/// Service interface for Integrations query operations.
/// </summary>
public interface IIntegrationsQueryService
{
  /// <summary>
  /// Gets Hyphen verification records matching the criteria.
  /// </summary>
  /// <param name="criteria">The filter criteria.</param>
  /// <returns>The matching Hyphen verification lookups.</returns>
  Task<IReadOnlyList<HyphenVerificationLookup>> GetHyphenVerificationsAsync(
    HyphenVerificationCriteria criteria);

  /// <summary>
  /// Gets Hyphen verification records for an investor bank detail.
  /// </summary>
  /// <param name="investorBankDetailId">The investor bank detail ID.</param>
  /// <returns>The Hyphen verification lookups.</returns>
  Task<IReadOnlyList<HyphenVerificationLookup>> GetHyphenVerificationsForBankDetailAsync(
    int investorBankDetailId);

  /// <summary>
  /// Gets a paged list of Global API log entries.
  /// </summary>
  /// <param name="pageRequest">The page request.</param>
  /// <returns>The paged result of Global API log lookups.</returns>
  Task<PageResult<GlobalApiLogLookup>> GetGlobalApiLogsPagedAsync(PageRequest pageRequest);
}
